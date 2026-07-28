using System.IO.Compression;
using System.Reflection;
using IgdrasilEngine.Engine.Graphics.Structures;
using IgdrasilEngine.Engine.Mathematics;
using IgdrasilEngine.Engine.Utils;
using IgdrasilEngine.Engine.Utils.Compression;
using IgdrasilLogging.Engine.Logging;
using static System.Text.Encoding;
using Random = IgdrasilEngine.Engine.Utils.Random;

namespace IgdrasilEngine.Engine.IO.Codecs.Image;

public static class MoonlightImageCodec
{
    private const int BlockSize = 4;
    private const int ChannelCount = 4;

    /// <summary>
    /// Максимальное количество базисных цветов в одном шаблоне.
    /// </summary>
    private const int BasisCount = 4;

    /// <summary>
    /// Имя формата изображения MoonLight Image.
    /// </summary>
    public const string FormatName = "mli";

    private static readonly byte[] Verifier = UTF8.GetBytes(FormatName);

    /// <summary>
    /// Формат:
    /// Patterns[patternIndex, basisIndex, y, x].
    ///
    /// Значение задаёт коэффициент соответствующего базисного цвета
    /// при реконструкции пикселя.
    ///
    /// Коэффициенты могут быть отрицательными.
    /// </summary>
    private static readonly float[,,,] DefaultPatterns;

    private static float[,,,] Patterns;
    private static float[,,] PatternPixelWeights = new float[0, 0, 0];
    private static float[,,] PatternLeastSquaresInverse = new float[0, 0, 0];
    private static float[,] PatternGraphFeatures = new float[0, 0];
    private static int[][] PatternTransitions = [];
    private static int[] AnchorPatternIndices = [];
    private static float[,] PatternSearchFeatures = new float[0, 0];
    private static PatternSearchNode[] PatternSearchNodes = [];
    private static int PatternSearchRootNode = -1;

    private static int PatternCount => Patterns.GetLength(0);

    private static int PatternBits =>
        PatternCount <= 1
            ? 0
            : (int)MathF.Ceiling(MathF.Log2(PatternCount));

    private const int PatternGraphFeatureCount = 18;
    private const int PatternGraphOrderWindow = 4;
    private const int PatternGraphNeighborCount = 24;
    private const int PatternGraphAnchorCount = 8;
    private const int PatternGraphMaxHops = 6;
    private const float PatternTrainingSaliencyBias = 0.35f;
    private const float PatternTrainingDuplicateFraction = 0.08f;
    private const float PatternLeastSquaresRidge = 1e-5f;
    private const int PatternSearchFeatureCount = 6;
    private const int PatternSearchLeafSize = 12;
    private const int PatternSearchSiblingLeafSize = 12;

    private enum PatternSearchMode
    {
        FullScan,
        Graph,
        TreeAndGraph
    }

    private const PatternSearchMode ActivePatternSearchMode =
        PatternSearchMode.Graph;

    public static ILogger? Logger = Igdrasil.Logger;

    public static void SetPatterns(float[,,,] patterns)
    {
        Patterns = patterns;
        RebuildPatternSearchCache(patterns);
    }

    public static void ResetPatterns()
    {
        Patterns = DefaultPatterns;
        RebuildPatternSearchCache(Patterns);
    }

    static MoonlightImageCodec()
    {
        var resources = new Resources(Assembly.GetExecutingAssembly());
        using var stream = resources.GetStream("IgdrasilEngine.Engine.IO.Codecs.Image.mlc_table.bin");
        if (stream is not null)
        {
            using var reader = new BinaryReader(stream);
            var count = reader.ReadInt32();
            DefaultPatterns = new float[count, 4, 4, 4];
            for (var i = 0; i < count; i++)
            for (var j = 0; j < 4; j++)
            for (var k = 0; k < 4; k++)
            for (var l = 0; l < 4; l++)
                DefaultPatterns[i, j, k, l] = reader.ReadSingle();
        }
        else DefaultPatterns = new float[0, 4, 4, 4];

        Patterns = DefaultPatterns;
        RebuildPatternSearchCache(Patterns);
    }

    private readonly record struct PatternFit(
        int PatternIndex,
        float[,] Colors,
        float Error);

    private readonly record struct EncodedBlockFit(
        int X,
        int Y,
        PatternFit Fit);

    private sealed class PatternSearchNode
    {
        public int LeftChild { get; init; } = -1;
        public int RightChild { get; init; } = -1;
        public float[] Normal { get; init; } =
            new float[PatternSearchFeatureCount];
        public float Threshold { get; init; }
        public int[] Candidates { get; init; } = [];

        public bool IsLeaf => Candidates.Length != 0;
    }

    public static byte[] Encode(
        RawImage image,
        byte colorBits = 6,
        byte luminanceBits = 8,
        byte alphaBits = 2,
        CompressionMethod compressionMethod = CompressionMethod.Deflate,
        int iterations = 16,
        float learningRate = 0.025f
    )
    {
        ArgumentNullException.ThrowIfNull(image);

        if (colorBits is < 1 or > 16)
            throw new ArgumentOutOfRangeException(nameof(colorBits));

        if (luminanceBits is < 1 or > 16)
            throw new ArgumentOutOfRangeException(nameof(luminanceBits));

        if (alphaBits is < 1 or > 16)
            throw new ArgumentOutOfRangeException(nameof(alphaBits));

        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);

        writer.Write(Verifier);
        writer.Write(alphaBits);
        writer.Write(colorBits);
        writer.Write(luminanceBits);
        writer.Write(image.Width);
        writer.Write(image.Height);

        var lMul = (1 << luminanceBits) - 1;
        var cMul = (1 << colorBits) - 1;
        var aMul = (1 << alphaBits) - 1;

        var blocksPerRow =
            ((int)image.Width + BlockSize - 1) / BlockSize;
        var blocksPerColumn =
            ((int)image.Height + BlockSize - 1) / BlockSize;
        var blockCount =
            blocksPerRow * blocksPerColumn;

        var initialBlockFits =
            new EncodedBlockFit[blockCount];

        Parallel.For(
            0,
            blockCount,
            blockIndex =>
            {
                var blockX = blockIndex % blocksPerRow;
                var blockY = blockIndex / blocksPerRow;
                var bx = blockX * BlockSize;
                var by = blockY * BlockSize;

                var fit = ComputeBlockFit(
                    image,
                    bx,
                    by,
                    lMul,
                    cMul,
                    aMul,
                    -1,
                    -1,
                    -1,
                    iterations,
                    learningRate);

                initialBlockFits[blockIndex] =
                    new EncodedBlockFit(
                        bx,
                        by,
                        fit);
            });

        var finalBlockFits = initialBlockFits;

        if (ActivePatternSearchMode != PatternSearchMode.FullScan &&
            PatternTransitions.Length == PatternCount)
        {
            var refinedBlockFits =
                new EncodedBlockFit[blockCount];

            Parallel.For(
                0,
                blockCount,
                blockIndex =>
                {
                    var blockX = blockIndex % blocksPerRow;
                    var blockY = blockIndex / blocksPerRow;
                    var bx = blockX * BlockSize;
                    var by = blockY * BlockSize;

                    var leftPatternIndex =
                        blockX > 0
                            ? initialBlockFits[
                                blockIndex - 1]
                                .Fit
                                .PatternIndex
                            : -1;

                    var topPatternIndex =
                        blockY > 0
                            ? initialBlockFits[
                                blockIndex - blocksPerRow]
                                .Fit
                                .PatternIndex
                            : -1;

                    var topLeftPatternIndex =
                        blockX > 0 &&
                        blockY > 0
                            ? initialBlockFits[
                                blockIndex -
                                blocksPerRow - 1]
                                .Fit
                                .PatternIndex
                            : -1;

                    var refinedFit = ComputeBlockFit(
                        image,
                        bx,
                        by,
                        lMul,
                        cMul,
                        aMul,
                        leftPatternIndex,
                        topPatternIndex,
                        topLeftPatternIndex,
                        iterations,
                        learningRate);

                    var initialFit =
                        initialBlockFits[blockIndex].Fit;

                    refinedBlockFits[blockIndex] =
                        new EncodedBlockFit(
                            bx,
                            by,
                            refinedFit.Error <= initialFit.Error
                                ? refinedFit
                                : initialFit);
                });

            finalBlockFits = refinedBlockFits;
        }

        var bitPosition = 0;
        ulong bitBuffer = 0;
        float error = 0;

        for (var blockIndex = 0;
             blockIndex < finalBlockFits.Length;
             blockIndex++)
        {
            var blockFit = finalBlockFits[blockIndex];
            error += blockFit.Fit.Error;
            WriteBlockFit(
                writer,
                blockFit.Fit,
                lMul,
                cMul,
                aMul,
                ref bitPosition,
                ref bitBuffer);
        }

        FlushBitBuffer(writer, ref bitBuffer, ref bitPosition);

        writer.Flush();

        Logger?.Debug("Average error: {0:0.0000%}", error * (BlockSize * BlockSize) / (image.Height * image.Width));
        return CompressionHelper.Compress(
            stream.ToArray(),
            CompressionLevel.Optimal,
            compressionMethod);
    }

    private static PatternFit ComputeBlockFit(
        RawImage image,
        int bx,
        int by,
        int lMul,
        int cMul,
        int aMul,
        int leftPatternIndex,
        int topPatternIndex,
        int topLeftPatternIndex,
        int iterations = 24,
        float learningRate = 0.08f)
    {
        var block = ReadBlock(image, bx, by);

        return SelectBestPattern(
            block,
            lMul,
            cMul,
            aMul,
            leftPatternIndex,
            topPatternIndex,
            topLeftPatternIndex,
            iterations,
            learningRate
        );
    }

    private static void WriteBlockFit(
        BinaryWriter writer,
        PatternFit fit,
        int lMul,
        int cMul,
        int aMul,
        ref int bitPosition,
        ref ulong bitBuffer)
    {
        if (PatternBits > 0)
        {
            WriteDataWithShift(
                writer,
                (ulong)fit.PatternIndex,
                PatternBits,
                ref bitBuffer,
                ref bitPosition);
        }

        /*
         * Здесь используется представление цвета:
         *
         * channel 0: luminance
         * channel 1: U в диапазоне [0, 1]
         * channel 2: V в диапазоне [0, 1]
         * channel 3: alpha
         *
         * Веса шаблона могут быть отрицательными, но сами найденные
         * базисные значения после решения ограничиваются диапазоном,
         * доступным текущему формату хранения.
         */
        for (var basis = 0; basis < BasisCount; basis++)
        {
            var l = QuantizeUnsigned(fit.Colors[basis, 0], lMul);
            var u = QuantizeUnsigned(fit.Colors[basis, 1], cMul);
            var v = QuantizeUnsigned(fit.Colors[basis, 2], cMul);
            var a = QuantizeUnsigned(fit.Colors[basis, 3], aMul);

            WriteDataWithShift(
                writer,
                (ulong)l,
                BitsRequired(lMul),
                ref bitBuffer,
                ref bitPosition);

            WriteDataWithShift(
                writer,
                (ulong)u,
                BitsRequired(cMul),
                ref bitBuffer,
                ref bitPosition);

            WriteDataWithShift(
                writer,
                (ulong)v,
                BitsRequired(cMul),
                ref bitBuffer,
                ref bitPosition);

            WriteDataWithShift(
                writer,
                (ulong)a,
                BitsRequired(aMul),
                ref bitBuffer,
                ref bitPosition);
        }
    }

    /// <summary>
    /// Читает блок изображения и преобразует RGB в LUV-подобное
    /// представление, использованное в NighthoggImageCodec.
    /// </summary>
    private static float[,,] ReadBlock(
        RawImage image,
        int bx,
        int by)
    {
        var block = new float[BlockSize, BlockSize, ChannelCount];

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var px = bx + x;
            var py = by + y;

            /*
             * Для неполных блоков повторяется крайний пиксель.
             * Это обычно лучше нулевого дополнения, поскольку не создаёт
             * искусственную чёрную границу.
             */
            px = int.Clamp(px, 0, (int)image.Width - 1);
            py = int.Clamp(py, 0, (int)image.Height - 1);

            var offset = (px + py * (int)image.Width) * 4;

            var r = image.Data[offset] / 255f;
            var g = image.Data[offset + 1] / 255f;
            var b = image.Data[offset + 2] / 255f;
            var a = image.Data[offset + 3] / 255f;

            var l = 0.2126f * r + 0.7152f * g + 0.0722f * b;
            var u = ((b - l) / 0.9278f + 1f) * 0.5f;
            var v = ((r - l) / 0.7874f + 1f) * 0.5f;

            block[x, y, 0] = l;
            block[x, y, 1] = u;
            block[x, y, 2] = v;
            block[x, y, 3] = a;
        }

        return block;
    }

    /// <summary>
    /// Выбирает шаблон, дающий минимальную ошибку после квантования цветов.
    /// </summary>
    private static PatternFit SelectBestPattern(
        float[,,] block,
        int lMul,
        int cMul,
        int aMul,
        int leftPatternIndex,
        int topPatternIndex,
        int topLeftPatternIndex,
        int iterations = 24,
        float learningRate = 0.08f)
    {
        if (ActivePatternSearchMode == PatternSearchMode.FullScan ||
            PatternCount <= 128)
        {
            return SelectBestPatternFullScan(
                block,
                lMul,
                cMul,
                aMul,
                iterations,
                learningRate);
        }

        if (PatternTransitions.Length != PatternCount)
        {
            return SelectBestPatternFullScan(
                block,
                lMul,
                cMul,
                aMul,
                iterations,
                learningRate);
        }

        var graphAnchorCount =
            GetPatternGraphAnchorCount();
        var graphSearchCandidateCount =
            GetPatternGraphSearchCandidateCount();
        var graphSearchExpansionCount =
            GetPatternGraphSearchExpansionCount();
        var graphFullEvaluationCount =
            GetPatternGraphFullEvaluationCount();

        var candidatePatternIndices = new int[
            graphAnchorCount +
            PatternSearchLeafSize +
            PatternSearchSiblingLeafSize +
            3];
        var seedCount = 0;

        if (ActivePatternSearchMode ==
            PatternSearchMode.TreeAndGraph)
        {
            AddTreeCandidates(
                block,
                ref candidatePatternIndices,
                ref seedCount);
        }

        for (var i = 0; i < AnchorPatternIndices.Length; i++)
        {
            AddPatternSeed(
                ref candidatePatternIndices,
                ref seedCount,
                AnchorPatternIndices[i]);
        }

        AddPatternSeed(
            ref candidatePatternIndices,
            ref seedCount,
            leftPatternIndex);
        AddPatternSeed(
            ref candidatePatternIndices,
            ref seedCount,
            topPatternIndex);
        AddPatternSeed(
            ref candidatePatternIndices,
            ref seedCount,
            topLeftPatternIndex);

        var evaluatedFits =
            new Dictionary<int, PatternFit>(seedCount * 8);
        var shortlistedPatternIndices = new int[
            int.Max(
                graphSearchCandidateCount,
                seedCount *
                (PatternGraphMaxHops + 1))];
        var shortlistedPatternCount = 0;
        var expandedPatternIndices = new int[
            graphSearchExpansionCount];
        var expandedPatternCount = 0;

        var bestFastFit = new PatternFit(
            PatternIndex: -1,
            Colors: new float[BasisCount, ChannelCount],
            Error: float.PositiveInfinity);

        for (var seedIndex = 0;
             seedIndex < seedCount;
             seedIndex++)
        {
            var seedPatternIndex =
                candidatePatternIndices[seedIndex];

            AddPatternSeed(
                ref shortlistedPatternIndices,
                ref shortlistedPatternCount,
                seedPatternIndex);

            var candidate =
                GetOrEvaluatePatternFitFast(
                    block,
                    seedPatternIndex,
                    lMul,
                    cMul,
                    aMul,
                    evaluatedFits);

            if (candidate.Error < bestFastFit.Error)
                bestFastFit = candidate;
        }

        ExpandBestPatternCandidates(
            block,
            lMul,
            cMul,
            aMul,
            evaluatedFits,
            ref shortlistedPatternIndices,
            ref shortlistedPatternCount,
            ref expandedPatternIndices,
            ref expandedPatternCount,
            ref bestFastFit,
            graphSearchExpansionCount,
            graphSearchCandidateCount);

        if (bestFastFit.PatternIndex >= 0 &&
            !evaluatedFits.ContainsKey(bestFastFit.PatternIndex))
        {
            evaluatedFits.Add(
                bestFastFit.PatternIndex,
                bestFastFit);
        }

        if (bestFastFit.PatternIndex >= 0)
        {
            var best = new PatternFit(
                PatternIndex: -1,
                Colors: new float[BasisCount, ChannelCount],
                Error: float.PositiveInfinity);

            for (var evaluationIndex = 0;
                 evaluationIndex < graphFullEvaluationCount;
                 evaluationIndex++)
            {
                var selectedIndex = -1;
                var selectedPatternIndex = -1;
                var selectedError = float.PositiveInfinity;

                for (var candidateIndex = 0;
                     candidateIndex < shortlistedPatternCount;
                     candidateIndex++)
                {
                    var patternIndex =
                        shortlistedPatternIndices[candidateIndex];

                    if (patternIndex < 0)
                        continue;

                    var fastFit =
                        evaluatedFits[patternIndex];

                    if (fastFit.Error >= selectedError)
                        continue;

                    selectedError = fastFit.Error;
                    selectedIndex = candidateIndex;
                    selectedPatternIndex = patternIndex;
                }

                if (selectedIndex < 0)
                    break;

                shortlistedPatternIndices[selectedIndex] = -1;

                var candidate = EvaluatePatternFit(
                    block,
                    selectedPatternIndex,
                    lMul,
                    cMul,
                    aMul,
                    iterations,
                    learningRate,
                    best.Error);

                if (candidate.Error < best.Error)
                    best = candidate;
            }

            if (best.PatternIndex >= 0)
                return best;
        }

        return SelectBestPatternFullScan(
            block,
            lMul,
            cMul,
            aMul,
            iterations,
            learningRate);
    }

    private static PatternFit SelectBestPatternFullScan(
        float[,,] block,
        int lMul,
        int cMul,
        int aMul,
        int iterations,
        float learningRate)
    {
        var best = new PatternFit(
            PatternIndex: -1,
            Colors: new float[BasisCount, ChannelCount],
            Error: float.PositiveInfinity);

        for (var patternIndex = 0;
             patternIndex < PatternCount;
             patternIndex++)
        {
            var candidate = EvaluatePatternFit(
                block,
                patternIndex,
                lMul,
                cMul,
                aMul,
                iterations,
                learningRate,
                best.Error);

            if (candidate.Error >= best.Error)
                continue;

            best = candidate;
        }

        if (best.PatternIndex < 0)
            throw new InvalidOperationException(
                "Не удалось подобрать шаблон для блока.");

        return best;
    }

    private static PatternFit GetOrEvaluatePatternFitFast(
        float[,,] block,
        int patternIndex,
        int lMul,
        int cMul,
        int aMul,
        Dictionary<int, PatternFit> evaluatedFits)
    {
        if (evaluatedFits.TryGetValue(
                patternIndex,
                out var cachedFit))
        {
            return cachedFit;
        }

        var fit = EvaluatePatternFit(
            block,
            patternIndex,
            lMul,
            cMul,
            aMul,
            iterations: 0,
            learningRate: 0f);

        evaluatedFits.Add(patternIndex, fit);
        return fit;
    }

    private static void ExpandBestPatternCandidates(
        float[,,] block,
        int lMul,
        int cMul,
        int aMul,
        Dictionary<int, PatternFit> evaluatedFits,
        ref int[] shortlistedPatternIndices,
        ref int shortlistedPatternCount,
        ref int[] expandedPatternIndices,
        ref int expandedPatternCount,
        ref PatternFit best,
        int expansionCount,
        int candidateCount)
    {
        for (var expansionIndex = 0;
             expansionIndex < expansionCount;
             expansionIndex++)
        {
            var currentPatternIndex = -1;
            var currentError = float.PositiveInfinity;

            for (var candidateIndex = 0;
                 candidateIndex < shortlistedPatternCount;
                 candidateIndex++)
            {
                var patternIndex =
                    shortlistedPatternIndices[candidateIndex];

                if (patternIndex < 0 ||
                    ContainsPatternSeed(
                        expandedPatternIndices,
                        expandedPatternCount,
                        patternIndex))
                {
                    continue;
                }

                var candidate =
                    GetOrEvaluatePatternFitFast(
                        block,
                        patternIndex,
                        lMul,
                        cMul,
                        aMul,
                        evaluatedFits);

                if (candidate.Error >= currentError)
                    continue;

                currentPatternIndex = patternIndex;
                currentError = candidate.Error;
            }

            if (currentPatternIndex < 0)
                break;

            AddPatternSeed(
                ref expandedPatternIndices,
                ref expandedPatternCount,
                currentPatternIndex);

            var currentFit =
                evaluatedFits[currentPatternIndex];

            if (currentFit.Error < best.Error)
                best = currentFit;

            var neighbors =
                PatternTransitions[currentPatternIndex];

            for (var i = 0; i < neighbors.Length; i++)
            {
                AddPatternSeed(
                    ref shortlistedPatternIndices,
                    ref shortlistedPatternCount,
                    neighbors[i]);

                var neighborFit =
                    GetOrEvaluatePatternFitFast(
                        block,
                        neighbors[i],
                        lMul,
                        cMul,
                        aMul,
                        evaluatedFits);

                if (neighborFit.Error < best.Error)
                    best = neighborFit;
            }

            TrimPatternCandidates(
                evaluatedFits,
                shortlistedPatternIndices,
                ref shortlistedPatternCount,
                candidateCount);
        }
    }

    private static PatternFit EvaluatePatternFit(
        float[,,] block,
        int patternIndex,
        int lMul,
        int cMul,
        int aMul,
        int iterations,
        float learningRate,
        float upperBoundError = float.PositiveInfinity)
    {
        var colors = SolveColorsLeastSquares(
            block,
            patternIndex,
            ridge: PatternLeastSquaresRidge);

        var error = CalculateQuantizedError(
            block,
            patternIndex,
            colors,
            lMul,
            cMul,
            aMul,
            upperBoundError);

        if (error < upperBoundError &&
            iterations > 0)
        {
            /*
             * Аналитическое решение используется как хорошая начальная
             * точка, после чего выполняется несколько шагов градиентного
             * спуска с учётом квантования.
             */
            OptimizeColors(
                block,
                patternIndex,
                colors,
                iterations,
                learningRate,
                lMul,
                cMul,
                aMul);

            error = CalculateQuantizedError(
                block,
                patternIndex,
                colors,
                lMul,
                cMul,
                aMul,
                upperBoundError);
        }

        return new PatternFit(
            patternIndex,
            colors,
            error);
    }

    private static void RebuildPatternSearchCache(
        float[,,,] patterns)
    {
        var patternCount = patterns.GetLength(0);

        if (patternCount == 0)
        {
            PatternPixelWeights = new float[0, 0, 0];
            PatternLeastSquaresInverse = new float[0, 0, 0];
            PatternGraphFeatures = new float[0, 0];
            PatternTransitions = [];
            AnchorPatternIndices = [];
            PatternSearchFeatures = new float[0, 0];
            PatternSearchNodes = [];
            PatternSearchRootNode = -1;
            return;
        }

        BuildPatternLeastSquaresCache(patterns);
        PatternGraphFeatures =
            BuildPatternGraphFeatures(patterns);
        PatternTransitions =
            BuildPatternTransitions(PatternGraphFeatures);
        AnchorPatternIndices =
            BuildAnchorPatternIndices(PatternGraphFeatures);

        if (ActivePatternSearchMode !=
            PatternSearchMode.TreeAndGraph)
        {
            PatternSearchFeatures = new float[0, 0];
            PatternSearchNodes = [];
            PatternSearchRootNode = -1;
            return;
        }

        PatternSearchFeatures =
            BuildPatternSearchFeatures(patterns);

        var patternIndices = new int[patternCount];

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        {
            patternIndices[patternIndex] = patternIndex;
        }

        var nodes = new List<PatternSearchNode>(patternCount * 2);
        PatternSearchRootNode =
            BuildPatternSearchTree(
                PatternSearchFeatures,
                patternIndices,
                nodes);
        PatternSearchNodes = nodes.ToArray();
    }

    private static float[,] BuildPatternGraphFeatures(
        float[,,,] patterns)
    {
        var patternCount = patterns.GetLength(0);
        var features = new float[
            patternCount,
            PatternGraphFeatureCount];

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        for (var basis = 1;
             basis < BasisCount;
             basis++)
        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var value = patterns[
                patternIndex,
                basis,
                y,
                x];

            var featureBase =
                (basis - 1) * 6;

            var centeredX =
                x - (BlockSize - 1) * 0.5f;
            var centeredY =
                y - (BlockSize - 1) * 0.5f;
            var diagonal =
                centeredX + centeredY;
            var antiDiagonal =
                centeredX - centeredY;
            var checker =
                ((x + y) & 1) == 0
                    ? 1f
                    : -1f;
            var radius =
                MathF.Abs(centeredX) +
                MathF.Abs(centeredY) - 1.5f;

            features[
                patternIndex,
                featureBase] +=
                value * centeredX;
            features[
                patternIndex,
                featureBase + 1] +=
                value * centeredY;
            features[
                patternIndex,
                featureBase + 2] +=
                value * diagonal;
            features[
                patternIndex,
                featureBase + 3] +=
                value * antiDiagonal;
            features[
                patternIndex,
                featureBase + 4] +=
                value * checker;
            features[
                patternIndex,
                featureBase + 5] +=
                value * radius;
        }

        return features;
    }

    private static void BuildPatternLeastSquaresCache(
        float[,,,] patterns)
    {
        var patternCount = patterns.GetLength(0);

        PatternPixelWeights = new float[
            patternCount,
            BasisCount,
            BlockSize * BlockSize];

        PatternLeastSquaresInverse = new float[
            patternCount,
            BasisCount,
            BasisCount];

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        {
            var gram = new float[
                BasisCount,
                BasisCount];

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
            {
                var pixelIndex = x + y * BlockSize;

                for (var basis = 0;
                     basis < BasisCount;
                     basis++)
                {
                    var weight =
                        patterns[
                            patternIndex,
                            basis,
                            y,
                            x];

                    PatternPixelWeights[
                        patternIndex,
                        basis,
                        pixelIndex] = weight;

                    for (var otherBasis = 0;
                         otherBasis < BasisCount;
                         otherBasis++)
                    {
                        gram[
                            basis,
                            otherBasis] +=
                            weight *
                            patterns[
                                patternIndex,
                                otherBasis,
                                y,
                                x];
                    }
                }
            }

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            {
                gram[basis, basis] +=
                    PatternLeastSquaresRidge;
            }

            var inverse =
                InvertSquareMatrix(gram);

            for (var row = 0; row < BasisCount; row++)
            for (var column = 0;
                 column < BasisCount;
                 column++)
            {
                PatternLeastSquaresInverse[
                    patternIndex,
                    row,
                    column] =
                    inverse[row, column];
            }
        }
    }

    private static float[,] BuildPatternSearchFeatures(
        float[,,,] patterns)
    {
        var patternCount = patterns.GetLength(0);
        var features = new float[
            patternCount,
            PatternSearchFeatureCount];

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var energy = 0f;

            for (var basis = 1;
                 basis < BasisCount;
                 basis++)
            {
                var value = patterns[
                    patternIndex,
                    basis,
                    y,
                    x];

                energy += value * value;
            }

            energy = MathF.Sqrt(energy);

            var centeredX =
                x - (BlockSize - 1) * 0.5f;

            var centeredY =
                y - (BlockSize - 1) * 0.5f;

            var diagonal =
                centeredX + centeredY;

            var antiDiagonal =
                centeredX - centeredY;

            var checker =
                ((x + y) & 1) == 0
                    ? 1f
                    : -1f;

            var radius =
                MathF.Abs(centeredX) +
                MathF.Abs(centeredY) - 1.5f;

            features[
                patternIndex,
                0] +=
                energy * centeredX;

            features[
                patternIndex,
                1] +=
                energy * centeredY;

            features[
                patternIndex,
                2] +=
                energy * diagonal;

            features[
                patternIndex,
                3] +=
                energy * antiDiagonal;

            features[
                patternIndex,
                4] +=
                energy * checker;

            features[
                patternIndex,
                5] +=
                energy * radius;
        }

        return features;
    }

    private static int[][] BuildPatternTransitions(
        float[,] features)
    {
        var patternCount = features.GetLength(0);
        var neighborLists = new List<int>[patternCount];

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        {
            neighborLists[patternIndex] =
                new List<int>(
                    PatternGraphNeighborCount * 2);
        }

        for (var featureIndex = 0;
             featureIndex < PatternGraphFeatureCount;
             featureIndex++)
        {
            var orderedIndices = new int[patternCount];

            for (var patternIndex = 0;
                 patternIndex < patternCount;
                 patternIndex++)
            {
                orderedIndices[patternIndex] =
                    patternIndex;
            }

            Array.Sort(
                orderedIndices,
                (left, right) =>
                    features[left, featureIndex]
                        .CompareTo(
                            features[
                                right,
                                featureIndex]));

            for (var orderIndex = 0;
                 orderIndex < patternCount;
                 orderIndex++)
            {
                var patternIndex =
                    orderedIndices[orderIndex];

                for (var delta = 1;
                     delta <= PatternGraphOrderWindow;
                     delta++)
                {
                    var previousIndex =
                        orderIndex - delta;

                    if (previousIndex >= 0)
                    {
                        AddPatternNeighbor(
                            neighborLists[patternIndex],
                            orderedIndices[previousIndex]);
                    }

                    var nextIndex =
                        orderIndex + delta;

                    if (nextIndex < patternCount)
                    {
                        AddPatternNeighbor(
                            neighborLists[patternIndex],
                            orderedIndices[nextIndex]);
                    }
                }
            }
        }

        var transitions = new int[patternCount][];

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        {
            var neighbors =
                neighborLists[patternIndex];

            neighbors.Sort(
                (left, right) =>
                    CalculateFeatureDistanceSquared(
                        features,
                        patternIndex,
                        left)
                        .CompareTo(
                            CalculateFeatureDistanceSquared(
                                features,
                                patternIndex,
                                right)));

            if (neighbors.Count >
                PatternGraphNeighborCount)
            {
                neighbors.RemoveRange(
                    PatternGraphNeighborCount,
                    neighbors.Count -
                    PatternGraphNeighborCount);
            }

            transitions[patternIndex] =
                neighbors.ToArray();
        }

        return transitions;
    }

    private static int[] BuildAnchorPatternIndices(
        float[,] features)
    {
        var patternCount = features.GetLength(0);
        var anchorCount =
            System.Math.Min(
                PatternGraphAnchorCount,
                patternCount);

        var orderedIndices = new int[patternCount];

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        {
            orderedIndices[patternIndex] =
                patternIndex;
        }

        Array.Sort(
            orderedIndices,
            (left, right) =>
                features[left, 0]
                    .CompareTo(features[right, 0]));

        var anchors = new int[anchorCount];
        var usedCount = 0;

        for (var anchorIndex = 0;
             anchorIndex < anchorCount;
             anchorIndex++)
        {
            var orderIndex =
                anchorCount == 1
                    ? patternCount / 2
                    : (int)MathF.Round(
                        anchorIndex *
                        (patternCount - 1f) /
                        (anchorCount - 1f));

            AddPatternSeed(
                ref anchors,
                ref usedCount,
                orderedIndices[orderIndex]);
        }

        if (usedCount == anchors.Length)
            return anchors;

        Array.Resize(ref anchors, usedCount);
        return anchors;
    }

    private static void AddPatternNeighbor(
        List<int> neighbors,
        int candidate)
    {
        for (var i = 0; i < neighbors.Count; i++)
        {
            if (neighbors[i] == candidate)
                return;
        }

        neighbors.Add(candidate);
    }

    private static float CalculateFeatureDistanceSquared(
        float[,] features,
        int leftPatternIndex,
        int rightPatternIndex)
    {
        var distance = 0f;

        for (var featureIndex = 0;
             featureIndex < PatternGraphFeatureCount;
             featureIndex++)
        {
            var delta =
                features[leftPatternIndex, featureIndex] -
                features[rightPatternIndex, featureIndex];
            distance += delta * delta;
        }

        return distance;
    }

    private static void AddTreeCandidates(
        float[,,] block,
        ref int[] candidatePatternIndices,
        ref int candidateCount)
    {
        if (PatternSearchRootNode < 0)
            return;

        Span<float> queryFeatures =
            stackalloc float[PatternSearchFeatureCount];
        BuildBlockSearchFeatures(
            block,
            queryFeatures);

        var nodeIndex = PatternSearchRootNode;
        var siblingNodeIndex = -1;
        var siblingMargin = float.PositiveInfinity;

        while (nodeIndex >= 0)
        {
            var node = PatternSearchNodes[nodeIndex];

            if (node.IsLeaf)
            {
                AddPatternCandidates(
                    ref candidatePatternIndices,
                    ref candidateCount,
                    node.Candidates);
                break;
            }

            var signedDistance =
                DotFeatures(
                    queryFeatures,
                    node.Normal) -
                node.Threshold;

            var primaryChild =
                signedDistance <= 0f
                    ? node.LeftChild
                    : node.RightChild;

            var secondaryChild =
                signedDistance <= 0f
                    ? node.RightChild
                    : node.LeftChild;

            var margin =
                MathF.Abs(signedDistance);

            if (margin < siblingMargin)
            {
                siblingMargin = margin;
                siblingNodeIndex = secondaryChild;
            }

            nodeIndex = primaryChild;
        }

        if (siblingNodeIndex >= 0)
        {
            AddLeafCandidates(
                siblingNodeIndex,
                ref candidatePatternIndices,
                ref candidateCount);
        }
    }

    private static void AddLeafCandidates(
        int nodeIndex,
        ref int[] candidatePatternIndices,
        ref int candidateCount)
    {
        while (nodeIndex >= 0)
        {
            var node = PatternSearchNodes[nodeIndex];

            if (node.IsLeaf)
            {
                AddPatternCandidates(
                    ref candidatePatternIndices,
                    ref candidateCount,
                    node.Candidates);
                return;
            }

            nodeIndex = node.LeftChild;
        }
    }

    private static void AddPatternCandidates(
        ref int[] candidatePatternIndices,
        ref int candidateCount,
        int[] candidates)
    {
        for (var i = 0; i < candidates.Length; i++)
        {
            AddPatternSeed(
                ref candidatePatternIndices,
                ref candidateCount,
                candidates[i]);
        }
    }

    private static int BuildPatternSearchTree(
        float[,] features,
        int[] patternIndices,
        List<PatternSearchNode> nodes)
    {
        if (patternIndices.Length <= PatternSearchLeafSize)
        {
            var leafIndex = nodes.Count;
            nodes.Add(new PatternSearchNode
            {
                Candidates = patternIndices
            });
            return leafIndex;
        }

        var splitFeature =
            FindBestSplitFeature(
                features,
                patternIndices);

        Array.Sort(
            patternIndices,
            (left, right) =>
                features[left, splitFeature]
                    .CompareTo(
                        features[right, splitFeature]));

        var mid = patternIndices.Length / 2;

        if (mid <= 0 || mid >= patternIndices.Length)
        {
            var degenerateLeafIndex = nodes.Count;
            nodes.Add(new PatternSearchNode
            {
                Candidates = patternIndices
            });
            return degenerateLeafIndex;
        }

        var leftIndices = new int[mid];
        var rightIndices =
            new int[patternIndices.Length - mid];

        Array.Copy(
            patternIndices,
            0,
            leftIndices,
            0,
            leftIndices.Length);
        Array.Copy(
            patternIndices,
            mid,
            rightIndices,
            0,
            rightIndices.Length);

        var leftCenter =
            ComputeFeatureCenter(
                features,
                leftIndices);
        var rightCenter =
            ComputeFeatureCenter(
                features,
                rightIndices);

        var normal = new float[
            PatternSearchFeatureCount];
        var normalNormSquared = 0f;

        for (var featureIndex = 0;
             featureIndex < PatternSearchFeatureCount;
             featureIndex++)
        {
            var value =
                rightCenter[featureIndex] -
                leftCenter[featureIndex];

            normal[featureIndex] = value;
            normalNormSquared += value * value;
        }

        if (normalNormSquared <= 1e-12f)
        {
            var fallbackLeafIndex = nodes.Count;
            nodes.Add(new PatternSearchNode
            {
                Candidates = patternIndices
            });
            return fallbackLeafIndex;
        }

        var midpointThreshold = 0f;

        for (var featureIndex = 0;
             featureIndex < PatternSearchFeatureCount;
             featureIndex++)
        {
            midpointThreshold +=
                normal[featureIndex] *
                (
                    leftCenter[featureIndex] +
                    rightCenter[featureIndex]
                ) * 0.5f;
        }

        var nodeIndex = nodes.Count;
        nodes.Add(new PatternSearchNode());

        var leftChild =
            BuildPatternSearchTree(
                features,
                leftIndices,
                nodes);
        var rightChild =
            BuildPatternSearchTree(
                features,
                rightIndices,
                nodes);

        nodes[nodeIndex] = new PatternSearchNode
        {
            LeftChild = leftChild,
            RightChild = rightChild,
            Normal = normal,
            Threshold = midpointThreshold
        };

        return nodeIndex;
    }

    private static int FindBestSplitFeature(
        float[,] features,
        int[] patternIndices)
    {
        var bestFeatureIndex = 0;
        var bestVariance = float.NegativeInfinity;

        for (var featureIndex = 0;
             featureIndex < PatternSearchFeatureCount;
             featureIndex++)
        {
            var mean = 0f;

            for (var i = 0; i < patternIndices.Length; i++)
            {
                mean +=
                    features[
                        patternIndices[i],
                        featureIndex];
            }

            mean /= patternIndices.Length;

            var variance = 0f;

            for (var i = 0; i < patternIndices.Length; i++)
            {
                var delta =
                    features[
                        patternIndices[i],
                        featureIndex] - mean;
                variance += delta * delta;
            }

            if (variance <= bestVariance)
                continue;

            bestVariance = variance;
            bestFeatureIndex = featureIndex;
        }

        return bestFeatureIndex;
    }

    private static float[] ComputeFeatureCenter(
        float[,] features,
        int[] patternIndices)
    {
        var center = new float[
            PatternSearchFeatureCount];

        for (var i = 0; i < patternIndices.Length; i++)
        for (var featureIndex = 0;
             featureIndex < PatternSearchFeatureCount;
             featureIndex++)
        {
            center[featureIndex] +=
                features[
                    patternIndices[i],
                    featureIndex];
        }

        var invCount =
            1f / patternIndices.Length;

        for (var featureIndex = 0;
             featureIndex < PatternSearchFeatureCount;
             featureIndex++)
        {
            center[featureIndex] *= invCount;
        }

        return center;
    }

    private static void BuildBlockSearchFeatures(
        float[,,] block,
        Span<float> features)
    {
        features.Clear();

        var meanL = 0f;
        var meanU = 0f;
        var meanV = 0f;
        var meanA = 0f;

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            meanL += block[x, y, 0];
            meanU += block[x, y, 1];
            meanV += block[x, y, 2];
            meanA += block[x, y, 3];
        }

        var invSampleCount =
            1f / (BlockSize * BlockSize);

        meanL *= invSampleCount;
        meanU *= invSampleCount;
        meanV *= invSampleCount;
        meanA *= invSampleCount;

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var centeredL =
                block[x, y, 0] - meanL;
            var centeredU =
                block[x, y, 1] - meanU;
            var centeredV =
                block[x, y, 2] - meanV;
            var centeredA =
                block[x, y, 3] - meanA;

            var alphaWeight =
                0.2f + 0.8f * block[x, y, 3];

            var energy =
                MathF.Sqrt(
                    centeredL * centeredL +
                    centeredU * centeredU +
                    centeredV * centeredV +
                    0.25f * centeredA * centeredA) *
                alphaWeight;

            var centeredX =
                x - (BlockSize - 1) * 0.5f;
            var centeredY =
                y - (BlockSize - 1) * 0.5f;
            var diagonal =
                centeredX + centeredY;
            var antiDiagonal =
                centeredX - centeredY;
            var checker =
                ((x + y) & 1) == 0
                    ? 1f
                    : -1f;
            var radius =
                MathF.Abs(centeredX) +
                MathF.Abs(centeredY) - 1.5f;

            features[0] += energy * centeredX;
            features[1] += energy * centeredY;
            features[2] += energy * diagonal;
            features[3] += energy * antiDiagonal;
            features[4] += energy * checker;
            features[5] += energy * radius;
        }
    }

    private static float DotFeatures(
        Span<float> left,
        float[] right)
    {
        var sum = 0f;

        for (var featureIndex = 0;
             featureIndex < PatternSearchFeatureCount;
             featureIndex++)
        {
            sum += left[featureIndex] * right[featureIndex];
        }

        return sum;
    }

    private static int GetPatternGraphAnchorCount()
    {
        return int.Clamp(
            6 + (int)MathF.Round(
                MathF.Log2(
                    MathF.Max(2, PatternCount)) - 7f),
            6,
            12);
    }

    private static int GetPatternGraphSearchExpansionCount()
    {
        return int.Clamp(
            16 + (int)MathF.Round(
                MathF.Log2(
                    MathF.Max(2, PatternCount)) * 2f),
            20,
            40);
    }

    private static int GetPatternGraphSearchCandidateCount()
    {
        return int.Clamp(
            GetPatternGraphSearchExpansionCount() * 3,
            48,
            128);
    }

    private static int GetPatternGraphFullEvaluationCount()
    {
        return int.Clamp(
            4 + (int)MathF.Round(
                MathF.Log2(
                    MathF.Max(2, PatternCount)) - 9f),
            4,
            10);
    }

    private static float CalculatePatternSearchFeatureDistanceSquared(
        float[,] features,
        int leftIndex,
        int rightIndex)
    {
        var sum = 0f;

        for (var featureIndex = 0;
             featureIndex < PatternSearchFeatureCount;
             featureIndex++)
        {
            var delta =
                features[leftIndex, featureIndex] -
                features[rightIndex, featureIndex];
            sum += delta * delta;
        }

        return sum;
    }

    private static void AddPatternSeed(
        ref int[] seeds,
        ref int seedCount,
        int patternIndex)
    {
        if ((uint)patternIndex >= (uint)PatternCount)
            return;

        for (var i = 0; i < seedCount; i++)
        {
            if (seeds[i] == patternIndex)
                return;
        }

        if (seedCount >= seeds.Length)
        {
            Array.Resize(
                ref seeds,
                int.Max(
                    seedCount + 1,
                    seeds.Length == 0
                        ? 8
                        : seeds.Length * 2));
        }

        seeds[seedCount++] = patternIndex;
    }

    private static bool ContainsPatternSeed(
        int[] seeds,
        int seedCount,
        int patternIndex)
    {
        for (var i = 0; i < seedCount; i++)
        {
            if (seeds[i] == patternIndex)
                return true;
        }

        return false;
    }

    private static void TrimPatternCandidates(
        Dictionary<int, PatternFit> evaluatedFits,
        int[] shortlistedPatternIndices,
        ref int shortlistedPatternCount,
        int candidateCount)
    {
        if (shortlistedPatternCount <=
            candidateCount)
        {
            return;
        }

        Array.Sort(
            shortlistedPatternIndices,
            0,
            shortlistedPatternCount,
            Comparer<int>.Create(
                (left, right) =>
                {
                    if (left < 0)
                        return right < 0 ? 0 : 1;

                    if (right < 0)
                        return -1;

                    var leftError =
                        evaluatedFits[left].Error;
                    var rightError =
                        evaluatedFits[right].Error;

                    var compare =
                        leftError.CompareTo(rightError);

                    return compare != 0
                        ? compare
                        : left.CompareTo(right);
                }));

        shortlistedPatternCount =
            candidateCount;
    }

    /// <summary>
    /// Решает задачу C = argmin ||P - WC||² отдельно для каждого
    /// цветового канала.
    ///
    /// Отрицательные значения W разрешены.
    /// </summary>
    private static float[,] SolveColorsLeastSquares(
        float[,,] block,
        int patternIndex,
        float ridge)
    {
        var rhs = new float[BasisCount, ChannelCount];
        var colors = new float[BasisCount, ChannelCount];
        if (PatternLeastSquaresInverse.GetLength(0) == PatternCount &&
            MathF.Abs(ridge - PatternLeastSquaresRidge) <= 1e-12f)
        {

            for (var pixelIndex = 0;
                 pixelIndex < BlockSize * BlockSize;
                 pixelIndex++)
            {
                var x = pixelIndex % BlockSize;
                var y = pixelIndex / BlockSize;

                for (var basis = 0;
                     basis < BasisCount;
                     basis++)
                {
                    var weight =
                        PatternPixelWeights[
                            patternIndex,
                            basis,
                            pixelIndex];

                    for (var channel = 0;
                         channel < ChannelCount;
                         channel++)
                    {
                        rhs[basis, channel] +=
                            weight *
                            block[x, y, channel];
                    }
                }
            }

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            for (var channel = 0;
                 channel < ChannelCount;
                 channel++)
            {
                var value = 0f;

                for (var otherBasis = 0;
                     otherBasis < BasisCount;
                     otherBasis++)
                {
                    value +=
                        PatternLeastSquaresInverse[
                            patternIndex,
                            basis,
                            otherBasis] *
                        rhs[otherBasis, channel];
                }

                colors[basis, channel] = value;
            }

            return colors;
        }

        var gram = new float[BasisCount, BasisCount];

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            for (var i = 0; i < BasisCount; i++)
            {
                var wi = Patterns[patternIndex, i, y, x];

                for (var j = 0; j < BasisCount; j++)
                {
                    var wj = Patterns[patternIndex, j, y, x];
                    gram[i, j] += wi * wj;
                }

                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    rhs[i, channel] +=
                        wi * block[x, y, channel];
                }
            }
        }

        for (var i = 0; i < BasisCount; i++)
            gram[i, i] += ridge;

        for (var channel = 0;
             channel < ChannelCount;
             channel++)
        {
            var channelRhs = new float[BasisCount];

            for (var i = 0; i < BasisCount; i++)
                channelRhs[i] = rhs[i, channel];

            var solution = SolveLinearSystem(
                gram,
                channelRhs);

            for (var i = 0; i < BasisCount; i++)
                colors[i, channel] = solution[i];
        }

        return colors;
    }

    /// <summary>
    /// Дооптимизирует базисные цвета Adam-оптимизатором с учётом
    /// фактической квантованной ошибки.
    ///
    /// Начальное решение уже получено методом наименьших квадратов,
    /// поэтому оптимизатор занимается главным образом поиском более удачной
    /// квантованной ячейки.
    /// </summary>
    private static void OptimizeColors(
        float[,,] block,
        int patternIndex,
        float[,] colors,
        int iterations,
        float learningRate,
        int lMul,
        int cMul,
        int aMul,
        float beta1 = 0.9f,
        float beta2 = 0.999f,
        float epsilon = 1e-8f,
        float gradientClip = 1f,
        int patience = 6)
    {
        if (iterations <= 0)
            return;

        var gradient = new float[
            BasisCount,
            ChannelCount];
        var quantizedColors = new float[
            BasisCount,
            ChannelCount];

        var firstMoment = new float[
            BasisCount,
            ChannelCount];

        var secondMoment = new float[
            BasisCount,
            ChannelCount];

        /*
         * Храним лучшее фактически квантованное решение,
         * а не просто последнее состояние Adam.
         */
        var bestColors = (float[,])colors.Clone();

        var bestError = CalculateQuantizedError(
            block,
            patternIndex,
            colors,
            lMul,
            cMul,
            aMul);

        var iterationsWithoutImprovement = 0;

        var normalization =
            2f /
            (BlockSize * BlockSize * ChannelCount);

        for (var iteration = 1;
             iteration <= iterations;
             iteration++)
        {
            Array.Clear(gradient);

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            for (var channel = 0;
                 channel < ChannelCount;
                 channel++)
            {
                quantizedColors[basis, channel] =
                    QuantizeColorChannel(
                        colors[basis, channel],
                        channel,
                        lMul,
                        cMul,
                        aMul);
            }

            /*
             * Градиент считается по квантованным цветам,
             * но производная квантизации аппроксимируется единицей:
             * straight-through estimator.
             */
            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
            {
                var pixelIndex = x + y * BlockSize;
                var sourceAlpha = block[x, y, 3];

                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    var reconstructed = 0f;

                    for (var basis = 0;
                         basis < BasisCount;
                         basis++)
                    {
                        reconstructed +=
                            PatternPixelWeights[
                                patternIndex,
                                basis,
                                pixelIndex] *
                            quantizedColors[
                                basis,
                                channel];
                    }

                    /*
                     * В CalculateQuantizedError результат ограничивается [0,1].
                     * Градиент тоже должен учитывать это ограничение.
                     *
                     * Если значение уже лежит за диапазоном и ошибка толкает
                     * его ещё дальше, соответствующий градиент бесполезен.
                     */
                    var clippedReconstructed =
                        reconstructed.Clamp(0f, 1f);

                    var error =
                        clippedReconstructed -
                        block[x, y, channel];

                    var importance =
                        channel == 3
                            ? 1f
                            : 0.05f +
                              0.95f * sourceAlpha;

                    var clampDerivative =
                        reconstructed is > 0f and < 1f
                            ? 1f
                            : 0f;

                    /*
                     * Полностью обнулять производную за clamp иногда плохо:
                     * параметр может никогда не вернуться в диапазон.
                     *
                     * Небольшая утечка сохраняет возможность восстановления.
                     */
                    var effectiveClampDerivative =
                        clampDerivative == 0f
                            ? 0.05f
                            : 1f;

                    for (var basis = 0;
                         basis < BasisCount;
                         basis++)
                    {
                        var weight =
                            PatternPixelWeights[
                                patternIndex,
                                basis,
                                pixelIndex];

                        gradient[basis, channel] +=
                            normalization *
                            importance *
                            error *
                            effectiveClampDerivative *
                            weight;
                    }
                }
            }

            /*
             * Глобальное ограничение нормы лучше покомпонентного:
             * оно сохраняет направление градиента.
             */
            ClipColorGradientByGlobalNorm(
                gradient,
                gradientClip);

            var beta1Correction =
                1f - MathF.Pow(beta1, iteration);

            var beta2Correction =
                1f - MathF.Pow(beta2, iteration);

            /*
             * Небольшое косинусное затухание позволяет сначала быстро
             * перескакивать между ячейками квантования, а затем уточнять
             * найденное решение.
             */
            var progress =
                iterations <= 1
                    ? 1f
                    : (iteration - 1f) /
                      (iterations - 1f);

            var scheduledLearningRate =
                learningRate *
                (
                    0.1f +
                    0.9f *
                    0.5f *
                    (
                        1f +
                        MathF.Cos(MathF.PI * progress)
                    )
                );

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            for (var channel = 0;
                 channel < ChannelCount;
                 channel++)
            {
                var g = gradient[basis, channel];

                firstMoment[basis, channel] =
                    beta1 *
                    firstMoment[basis, channel] +
                    (1f - beta1) * g;

                secondMoment[basis, channel] =
                    beta2 *
                    secondMoment[basis, channel] +
                    (1f - beta2) *
                    g *
                    g;

                var correctedFirstMoment =
                    firstMoment[basis, channel] /
                    beta1Correction;

                var correctedSecondMoment =
                    secondMoment[basis, channel] /
                    beta2Correction;

                colors[basis, channel] -=
                    scheduledLearningRate *
                    correctedFirstMoment /
                    (
                        MathF.Sqrt(correctedSecondMoment) +
                        epsilon
                    );

                colors[basis, channel] =
                    colors[basis, channel]
                        .Clamp(0f, 1f);
            }

            var currentError =
                CalculateQuantizedError(
                    block,
                    patternIndex,
                    colors,
                    lMul,
                    cMul,
                    aMul);

            if (currentError + 1e-9f < bestError)
            {
                bestError = currentError;
                CopyColors(colors, bestColors);
                iterationsWithoutImprovement = 0;
            }
            else
            {
                iterationsWithoutImprovement++;
            }

            if (iterationsWithoutImprovement >= patience)
                break;
        }

        /*
         * Adam мог закончить в менее удачной квантованной ячейке,
         * поэтому возвращаем сохранённый минимум.
         */
        CopyColors(bestColors, colors);

        /*
         * Для 16 параметров дешёвый дискретный локальный поиск часто
         * полезнее ещё десятка градиентных итераций.
         */
        RefineQuantizedColors(
            block,
            patternIndex,
            colors,
            lMul,
            cMul,
            aMul,
            passes: 2);
    }

    private static void ClipColorGradientByGlobalNorm(
        float[,] gradient,
        float maximumNorm)
    {
        if (!(maximumNorm > 0f))
            return;

        var squaredNorm = 0f;

        for (var basis = 0;
             basis < BasisCount;
             basis++)
        for (var channel = 0;
             channel < ChannelCount;
             channel++)
        {
            var value = gradient[basis, channel];
            squaredNorm += value * value;
        }

        var norm = MathF.Sqrt(squaredNorm);

        if (norm <= maximumNorm || norm <= 1e-12f)
            return;

        var multiplier = maximumNorm / norm;

        for (var basis = 0;
             basis < BasisCount;
             basis++)
        for (var channel = 0;
             channel < ChannelCount;
             channel++)
        {
            gradient[basis, channel] *= multiplier;
        }
    }

    private static void CopyColors(
        float[,] source,
        float[,] destination)
    {
        for (var basis = 0;
             basis < BasisCount;
             basis++)
        for (var channel = 0;
             channel < ChannelCount;
             channel++)
        {
            destination[basis, channel] =
                source[basis, channel];
        }
    }

    /// <summary>
    /// Выполняет coordinate descent непосредственно по квантованным уровням.
    ///
    /// Для каждого цветового компонента проверяет соседние значения.
    /// Это позволяет исправлять ситуации, в которых STE-градиент не видит
    /// настоящую ступенчатую структуру функции ошибки.
    /// </summary>
    private static void RefineQuantizedColors(
        float[,,] block,
        int patternIndex,
        float[,] colors,
        int lMul,
        int cMul,
        int aMul,
        int passes)
    {
        var bestError =
            CalculateQuantizedError(
                block,
                patternIndex,
                colors,
                lMul,
                cMul,
                aMul);

        for (var pass = 0; pass < passes; pass++)
        {
            var improved = false;

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            for (var channel = 0;
                 channel < ChannelCount;
                 channel++)
            {
                var multiplier = channel switch
                {
                    0 => lMul,
                    1 or 2 => cMul,
                    3 => aMul,
                    _ => throw new ArgumentOutOfRangeException(
                        nameof(channel))
                };

                if (multiplier <= 0)
                    continue;

                var originalQuantized =
                    QuantizeUnsigned(
                        colors[basis, channel],
                        multiplier);

                var bestQuantized = originalQuantized;

                /*
                 * Помимо ближайших уровней можно проверить ±2,
                 * если цветовых битов мало.
                 */
                var radius =
                    multiplier <= 15
                        ? 2
                        : 1;

                for (var delta = -radius;
                     delta <= radius;
                     delta++)
                {
                    var candidateQuantized =
                        int.Clamp(
                            originalQuantized + delta,
                            0,
                            multiplier);

                    colors[basis, channel] =
                        candidateQuantized /
                        (float)multiplier;

                    var candidateError =
                        CalculateQuantizedError(
                            block,
                            patternIndex,
                            colors,
                            lMul,
                            cMul,
                            aMul);

                    if (candidateError + 1e-9f >= bestError)
                        continue;

                    bestError = candidateError;
                    bestQuantized = candidateQuantized;
                    improved = true;
                }

                colors[basis, channel] =
                    bestQuantized /
                    (float)multiplier;
            }

            if (!improved)
                break;
        }
    }

    /// <summary>
    /// Совместно оптимизирует веса и цвета.
    ///
    /// Подходит для обучения кодовой книги или для варианта формата,
    /// в котором поправки весов передаются декодеру.
    /// </summary>
    private static void OptimizePatternAndColors(
        float[,,] block,
        float[,,] weights,
        float[,] colors,
        int iterations = 128,
        float learningRate = 0.03f,
        float templateRegularization = 0.001f)
    {
        var initialWeights = (float[,,])weights.Clone();

        var colorGradient =
            new float[BasisCount, ChannelCount];

        var weightGradient =
            new float[BasisCount, BlockSize, BlockSize];

        for (var iteration = 0;
             iteration < iterations;
             iteration++)
        {
            Array.Clear(colorGradient);
            Array.Clear(weightGradient);

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
            {
                Span<float> reconstructed =
                    stackalloc float[ChannelCount];

                for (var basis = 0;
                     basis < BasisCount;
                     basis++)
                {
                    var weight = weights[basis, y, x];

                    for (var channel = 0;
                         channel < ChannelCount;
                         channel++)
                    {
                        reconstructed[channel] +=
                            weight * colors[basis, channel];
                    }
                }

                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    var error =
                        reconstructed[channel] -
                        block[x, y, channel];

                    for (var basis = 0;
                         basis < BasisCount;
                         basis++)
                    {
                        colorGradient[basis, channel] +=
                            error * weights[basis, y, x];

                        weightGradient[basis, y, x] +=
                            error * colors[basis, channel];
                    }
                }
            }

            var normalization =
                2f / (BlockSize * BlockSize * ChannelCount);

            var step =
                learningRate /
                MathF.Sqrt(iteration + 1f);

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            {
                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    colors[basis, channel] -=
                        step *
                        normalization *
                        colorGradient[basis, channel];
                }

                /*
                 * Нормализация базисного цвета устраняет масштабную
                 * неоднозначность:
                 *
                 *     w * c = (w * s) * (c / s)
                 */
                var normSquared = 0f;

                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    normSquared +=
                        colors[basis, channel] *
                        colors[basis, channel];
                }

                var norm = MathF.Sqrt(normSquared);

                if (norm > 1e-6f)
                {
                    for (var channel = 0;
                         channel < ChannelCount;
                         channel++)
                    {
                        colors[basis, channel] /= norm;
                    }

                    for (var y = 0; y < BlockSize; y++)
                    for (var x = 0; x < BlockSize; x++)
                    {
                        weights[basis, y, x] *= norm;
                    }
                }

                for (var y = 0; y < BlockSize; y++)
                for (var x = 0; x < BlockSize; x++)
                {
                    var regularizationGradient =
                        templateRegularization *
                        (
                            weights[basis, y, x] -
                            initialWeights[basis, y, x]
                        );

                    weights[basis, y, x] -=
                        step *
                        (
                            normalization *
                            weightGradient[basis, y, x] +
                            regularizationGradient
                        );
                }
            }
        }
    }

    private static float CalculateQuantizedError(
        float[,,] block,
        int patternIndex,
        float[,] colors,
        int lMul,
        int cMul,
        int aMul,
        float upperBoundError = float.PositiveInfinity)
    {
        Span<float> quantizedColors =
            stackalloc float[BasisCount * ChannelCount];

        for (var basis = 0;
             basis < BasisCount;
             basis++)
        for (var channel = 0;
             channel < ChannelCount;
             channel++)
        {
            quantizedColors[
                basis * ChannelCount +
                channel] =
                QuantizeColorChannel(
                    colors[basis, channel],
                    channel,
                    lMul,
                    cMul,
                    aMul);
        }

        var maximumAccumulatedError =
            float.IsFinite(upperBoundError)
                ? upperBoundError *
                  CalculateBlockImportanceSum(block)
                : float.PositiveInfinity;

        var error = 0f;
        var divisor = 0f;

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var sourceAlpha = block[x, y, 3];

            for (var channel = 0;
                 channel < ChannelCount;
                 channel++)
            {
                var reconstructed = 0f;

                for (var basis = 0;
                     basis < BasisCount;
                     basis++)
                {
                    reconstructed +=
                        PatternPixelWeights[
                            patternIndex,
                            basis,
                            x + y * BlockSize] *
                        quantizedColors[
                            basis * ChannelCount +
                            channel];
                }

                reconstructed = reconstructed.Clamp(0f, 1f);

                var difference =
                    reconstructed -
                    block[x, y, channel];

                /*
                 * Цветовая ошибка прозрачных пикселей менее значима,
                 * но ошибка самого alpha-канала учитывается всегда.
                 */
                var importance =
                    channel == 3
                        ? 1f
                        : 0.05f + 0.95f * sourceAlpha;

                error +=
                    difference *
                    difference *
                    importance;

                divisor += importance;

                if (error > maximumAccumulatedError)
                {
                    return upperBoundError + 1e-6f;
                }
            }
        }

        return divisor > 0f
            ? error / divisor
            : 0f;
    }

    private static float CalculateBlockImportanceSum(
        float[,,] block)
    {
        var total = 0f;

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var alpha = block[x, y, 3];
            total +=
                3f * (0.05f + 0.95f * alpha) +
                1f;
        }

        return total;
    }

    private static float QuantizeColorChannel(
        float value,
        int channel,
        int lMul,
        int cMul,
        int aMul)
    {
        var multiplier = channel switch
        {
            0 => lMul,
            1 or 2 => cMul,
            3 => aMul,
            _ => throw new ArgumentOutOfRangeException(nameof(channel))
        };

        if (multiplier <= 0)
            return 0f;

        var quantized = QuantizeUnsigned(value, multiplier);

        return quantized / (float)multiplier;
    }

    private static int QuantizeUnsigned(
        float value,
        int multiplier)
    {
        value = value.Clamp(0f, 1f);

        return int.Clamp(
            (int)MathF.Round(value * multiplier),
            0,
            multiplier);
    }

    /// <summary>
    /// Решает небольшую систему линейных уравнений методом Гаусса
    /// с выбором главного элемента.
    /// </summary>
    private static float[] SolveLinearSystem(
        float[,] matrix,
        float[] vector)
    {
        var size = vector.Length;
        var augmented = new double[size, size + 1];

        for (var row = 0; row < size; row++)
        {
            for (var column = 0;
                 column < size;
                 column++)
            {
                augmented[row, column] =
                    matrix[row, column];
            }

            augmented[row, size] = vector[row];
        }

        for (var pivot = 0; pivot < size; pivot++)
        {
            var bestRow = pivot;
            var bestValue =
                double.Abs(augmented[pivot, pivot]);

            for (var row = pivot + 1;
                 row < size;
                 row++)
            {
                var value =
                    double.Abs(augmented[row, pivot]);

                if (value <= bestValue)
                    continue;

                bestValue = value;
                bestRow = row;
            }

            if (bestRow != pivot)
            {
                for (var column = pivot;
                     column <= size;
                     column++)
                {
                    (
                            augmented[pivot, column],
                            augmented[bestRow, column]
                        ) =
                        (
                            augmented[bestRow, column],
                            augmented[pivot, column]
                        );
                }
            }

            var diagonal = augmented[pivot, pivot];

            if (double.Abs(diagonal) < 1e-12)
                diagonal = diagonal < 0 ? -1e-12 : 1e-12;

            for (var column = pivot;
                 column <= size;
                 column++)
            {
                augmented[pivot, column] /= diagonal;
            }

            for (var row = 0; row < size; row++)
            {
                if (row == pivot)
                    continue;

                var factor = augmented[row, pivot];

                if (double.Abs(factor) < 1e-20)
                    continue;

                for (var column = pivot;
                     column <= size;
                     column++)
                {
                    augmented[row, column] -=
                        factor * augmented[pivot, column];
                }
            }
        }

        var result = new float[size];

        for (var row = 0; row < size; row++)
            result[row] = (float)augmented[row, size];

        return result;
    }

    private static float[,] InvertSquareMatrix(
        float[,] matrix)
    {
        var size = matrix.GetLength(0);
        var inverse = new float[size, size];

        for (var column = 0; column < size; column++)
        {
            var basisVector = new float[size];
            basisVector[column] = 1f;

            var solution = SolveLinearSystem(
                matrix,
                basisVector);

            for (var row = 0; row < size; row++)
                inverse[row, column] = solution[row];
        }

        return inverse;
    }

    private static int BitsRequired(int maximumValue)
    {
        if (maximumValue <= 0)
            return 0;

        return 32 - int.LeadingZeroCount(maximumValue);
    }

    private static void WriteDataWithShift(
        BinaryWriter stream,
        ulong value,
        int bitCount,
        ref ulong buffer,
        ref int position)
    {
        if (bitCount == 0)
            return;

        if (bitCount is < 0 or > 63)
            throw new ArgumentOutOfRangeException(nameof(bitCount));

        var mask = (1UL << bitCount) - 1UL;
        buffer |= (value & mask) << position;
        position += bitCount;

        while (position >= 8)
        {
            stream.Write((byte)(buffer & 0xFF));
            buffer >>= 8;
            position -= 8;
        }
    }

    private static ulong ReadDataOfSize(
        BinaryReader stream,
        int bitCount,
        ref ulong buffer,
        ref int position)
    {
        if (bitCount == 0)
            return 0;

        if (bitCount is < 0 or > 63)
            throw new ArgumentOutOfRangeException(nameof(bitCount));

        while (position < bitCount)
        {
            buffer |= (ulong)stream.ReadByte() << position;
            position += 8;
        }

        var mask = (1UL << bitCount) - 1UL;
        var value = buffer & mask;

        buffer >>= bitCount;
        position -= bitCount;

        return value;
    }

    private static void FlushBitBuffer(
        BinaryWriter writer,
        ref ulong buffer,
        ref int position)
    {
        while (position > 0)
        {
            writer.Write((byte)(buffer & 0xFF));
            buffer >>= 8;
            position -= int.Min(position, 8);
        }

        buffer = 0;
        position = 0;
    }

    /// <summary>
    /// Декодирует изображение из формата MoonLight Image.
    /// </summary>
    /// <param name="imageData">Закодированные данные изображения.</param>
    /// <param name="compressionMethod">Метод внешнего сжатия.</param>
    /// <returns>Декодированное изображение.</returns>
    /// <exception cref="ArgumentNullException">
    /// Переданный массив данных равен null.
    /// </exception>
    /// <exception cref="FormatException">
    /// Данные имеют неверную сигнатуру или содержат повреждённый шаблон.
    /// </exception>
    public static RawImage Decode(
        byte[] imageData,
        CompressionMethod compressionMethod = CompressionMethod.Deflate)
    {
        ArgumentNullException.ThrowIfNull(imageData);

        var decompressed = CompressionHelper.Decompress(
            imageData,
            compressionMethod);

        using var stream = new MemoryStream(decompressed);
        using var reader = new BinaryReader(stream);

        // Нельзя использовать Any с ReadByte:
        // Any завершится после первого несовпадения и оставит поток
        // на неправильной позиции.
        for (var i = 0; i < Verifier.Length; i++)
        {
            if (reader.ReadByte() != Verifier[i])
                throw new FormatException(
                    "MoonLight Image codec signature mismatch.");
        }

        var alphaBits = reader.ReadByte();
        var colorBits = reader.ReadByte();
        var luminanceBits = reader.ReadByte();

        ValidateBitCount(alphaBits, nameof(alphaBits));
        ValidateBitCount(colorBits, nameof(colorBits));
        ValidateBitCount(luminanceBits, nameof(luminanceBits));

        var width = reader.ReadUInt32();
        var height = reader.ReadUInt32();

        if (width == 0 || height == 0)
            throw new FormatException(
                "Image dimensions must be greater than zero.");

        var pixelCount = checked((long)width * height);

        if (pixelCount > int.MaxValue / 4)
            throw new FormatException(
                "Decoded image is too large.");

        var data = new byte[checked((int)pixelCount * 4)];

        var lMul = (1 << luminanceBits) - 1;
        var cMul = (1 << colorBits) - 1;
        var aMul = (1 << alphaBits) - 1;

        var lBits = BitsRequired(lMul);
        var cBits = BitsRequired(cMul);
        var aBits = BitsRequired(aMul);

        var bitPosition = 0;
        ulong bitBuffer = 0;

        var colors = new float[BasisCount, ChannelCount];

        for (var by = 0; by < height; by += BlockSize)
        for (var bx = 0; bx < width; bx += BlockSize)
        {
            var patternIndex = PatternBits == 0
                ? 0
                : (int)ReadDataOfSize(
                    reader,
                    PatternBits,
                    ref bitBuffer,
                    ref bitPosition);

            if ((uint)patternIndex >= (uint)PatternCount)
            {
                throw new FormatException(
                    $"Invalid pattern index: {patternIndex}.");
            }

            for (var basis = 0; basis < BasisCount; basis++)
            {
                colors[basis, 0] =
                    ReadNormalizedValue(
                        reader,
                        lBits,
                        lMul,
                        ref bitBuffer,
                        ref bitPosition);

                colors[basis, 1] =
                    ReadNormalizedValue(
                        reader,
                        cBits,
                        cMul,
                        ref bitBuffer,
                        ref bitPosition);

                colors[basis, 2] =
                    ReadNormalizedValue(
                        reader,
                        cBits,
                        cMul,
                        ref bitBuffer,
                        ref bitPosition);

                colors[basis, 3] =
                    ReadNormalizedValue(
                        reader,
                        aBits,
                        aMul,
                        ref bitBuffer,
                        ref bitPosition);
            }

            DecodeBlock(
                data,
                width,
                height,
                bx,
                by,
                patternIndex,
                colors);
        }

        return new RawImage(width, height, data);
    }

    /// <summary>
    /// Восстанавливает один блок изображения как линейную комбинацию
    /// базисных цветов и весов выбранного шаблона.
    /// </summary>
    private static void DecodeBlock(
        byte[] destination,
        uint imageWidth,
        uint imageHeight,
        int bx,
        int by,
        int patternIndex,
        float[,] colors)
    {
        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var px = bx + (uint)x;
            var py = by + (uint)y;

            // Крайний блок мог быть дополнен при кодировании.
            // Дополненные пиксели в результат не записываются.
            if (px >= imageWidth || py >= imageHeight)
                continue;

            var l = 0f;
            var u = 0f;
            var v = 0f;
            var a = 0f;

            for (var basis = 0; basis < BasisCount; basis++)
            {
                var weight = Patterns[
                    patternIndex,
                    basis,
                    y,
                    x];

                l += weight * colors[basis, 0];
                u += weight * colors[basis, 1];
                v += weight * colors[basis, 2];
                a += weight * colors[basis, 3];
            }

            /*
             * Из-за отрицательных весов восстановленное значение может
             * выйти за представимый диапазон.
             */
            l = l.Clamp(0f, 1f);
            u = u.Clamp(0f, 1f);
            v = v.Clamp(0f, 1f);
            a = a.Clamp(0f, 1f);

            // Обратное преобразование из формата Nighthogg:
            //
            // u = ((b - l) / 0.9278 + 1) / 2
            // v = ((r - l) / 0.7874 + 1) / 2
            var blueDifference = (u * 2f - 1f) * 0.9278f;
            var redDifference = (v * 2f - 1f) * 0.7874f;

            var r = l + redDifference;
            var b = l + blueDifference;
            var g = l -
                    (
                        0.2126f * redDifference +
                        0.0722f * blueDifference
                    ) / 0.7152f;

            r = r.Clamp(0f, 1f);
            g = g.Clamp(0f, 1f);
            b = b.Clamp(0f, 1f);

            var offset = checked(
                ((int)px + (int)py * (int)imageWidth) * 4);

            destination[offset] = FloatToByte(r);
            destination[offset + 1] = FloatToByte(g);
            destination[offset + 2] = FloatToByte(b);
            destination[offset + 3] = FloatToByte(a);
        }
    }

    /// <summary>
    /// Читает беззнаковое квантованное число и переводит его
    /// в диапазон [0; 1].
    /// </summary>
    private static float ReadNormalizedValue(
        BinaryReader reader,
        int bitCount,
        int multiplier,
        ref ulong bitBuffer,
        ref int bitPosition)
    {
        if (multiplier <= 0 || bitCount == 0)
            return 0f;

        var value = ReadDataOfSize(
            reader,
            bitCount,
            ref bitBuffer,
            ref bitPosition);

        return value / (float)multiplier;
    }

    private static byte FloatToByte(float value)
    {
        return (byte)int.Clamp(
            (int)MathF.Round(value * 255f),
            0,
            255);
    }

    private static void ValidateBitCount(
        byte bitCount,
        string parameterName)
    {
        if (bitCount is < 1 or > 16)
        {
            throw new FormatException(
                $"Invalid {parameterName}: {bitCount}. " +
                "Expected a value from 1 to 16.");
        }
    }

    /// <summary>
    /// Строит таблицу пространственных паттернов по набору изображений.
    ///
    /// Алгоритм представляет каждый блок как:
    ///
    ///     block[x, y, channel]
    ///         ≈ Σ pattern[p, basis, y, x] * color[basis, channel]
    ///
    /// Первый базис всегда равен единице и представляет основной цвет.
    /// Остальные базисы могут содержать положительные и отрицательные веса.
    /// </summary>
    /// <param name="images">Обучающие изображения.</param>
    /// <param name="patternCount">Количество паттернов в таблице.</param>
    /// <param name="epochs">Количество эпох кластеризации.</param>
    /// <param name="maxBlocks">
    /// Максимальное количество блоков, используемых для обучения.
    /// Ограничивает расход памяти и длительность обучения.
    /// </param>
    /// <param name="learningRate">Начальная скорость изменения паттернов.</param>
    /// <param name="ridge">
    /// Регуляризация решения цветовых коэффициентов.
    /// </param>
    /// <param name="spatialRegularization">
    /// Сила сглаживания соседних значений паттерна.
    /// </param>
    /// <param name="seed">Seed генератора инициализации.</param>
    /// <returns>
    /// Таблица в формате [pattern, basis, y, x].
    /// </returns>
    public static float[,,,] BuildPatternTable(
        IReadOnlyList<RawImage> images,
        int patternCount,
        int epochs = 32,
        int maxBlocks = 100_000,
        float learningRate = 0.01f,
        float ridge = 1e-4f,
        float spatialRegularization = 0.0005f,
        float beta1 = 0.9f,
        float beta2 = 0.999f,
        float adamEpsilon = 1e-8f,
        float weightDecay = 1e-5f,
        float gradientClip = 1f,
        int seed = 12345)
    {
        ArgumentNullException.ThrowIfNull(images);

        if (images.Count == 0)
            throw new ArgumentException(
                "Не передано ни одного изображения.",
                nameof(images));

        if (patternCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(patternCount));

        if (epochs <= 0)
            throw new ArgumentOutOfRangeException(nameof(epochs));

        if (maxBlocks <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxBlocks));

        if (!(learningRate > 0f))
            throw new ArgumentOutOfRangeException(nameof(learningRate));

        var blocks = CollectTrainingBlocks(
            images,
            maxBlocks,
            seed);

        if (blocks.Count == 0)
        {
            throw new ArgumentException(
                "Из переданных изображений не удалось получить блоки.",
                nameof(images));
        }

        var patterns = InitializePatternTable(
            blocks,
            patternCount,
            ridge,
            seed);

        var assignments = new int[blocks.Count];
        var assignmentErrors = new float[blocks.Count];
        var optimizer = new PatternAdamState(
            patternCount,
            BasisCount,
            BlockSize);

        for (var epoch = 0; epoch < epochs; epoch++)
        {
            /*
             * E-шаг:
             * каждому блоку выбирается ближайший паттерн.
             */
            AssignBlocksToPatterns(
                blocks,
                patterns,
                assignments,
                assignmentErrors,
                ridge);

            /*
             * M-шаг:
             * паттерны дооптимизируются по назначенным блокам.
             */
            UpdatePatternsAdamW(
                blocks,
                patterns,
                assignments,
                optimizer,
                learningRate,
                ridge,
                spatialRegularization,
                beta1,
                beta2,
                adamEpsilon,
                weightDecay,
                gradientClip);

            /*
             * Пустые кластеры переинициализируются блоками,
             * которые хуже всего описываются текущей таблицей.
             */
            ReinitializeEmptyPatterns(
                blocks,
                patterns,
                assignments,
                assignmentErrors,
                ridge,
                seed + epoch,
                optimizer);

            ReinitializeDuplicatePatterns(
                blocks,
                patterns,
                assignments,
                assignmentErrors,
                ridge,
                seed + epochs + epoch,
                optimizer);

            // CanonicalizePatterns(patterns);
            if ((epoch + 1) % 8 == 0)
            {
                CanonicalizePatterns(patterns);
                optimizer = new PatternAdamState(
                    patternCount,
                    BasisCount,
                    BlockSize);
            }

            var averageError = 0f;

            for (var i = 0; i < assignmentErrors.Length; i++)
                averageError += assignmentErrors[i];

            averageError /= assignmentErrors.Length;

            Logger?.Info(
                $"Moonlight pattern training: " +
                $"epoch {epoch + 1}/{epochs}, " +
                $"error = {averageError:F8}");
        }
        // CanonicalizePatterns(patterns);

        /*
         * Последний assignment нужен для получения ошибки уже после
         * заключительного обновления.
         */
        AssignBlocksToPatterns(
            blocks,
            patterns,
            assignments,
            assignmentErrors,
            ridge);

        return patterns;
    }

    private static List<float[,,]> CollectTrainingBlocks(
        IReadOnlyList<RawImage> images,
        int maxBlocks,
        int seed)
    {
        var random = new System.Random(seed);
        var blocks = new List<float[,,]>(
            int.Min(maxBlocks, 4096));
        var saliencyScores = new List<float>(
            int.Min(maxBlocks, 4096));

        long observedBlocks = 0;

        foreach (var image in images)
        {
            if (image.Width == 0 || image.Height == 0)
                continue;

            for (var by = 0; by < image.Height; by += BlockSize)
            for (var bx = 0; bx < image.Width; bx += BlockSize)
            {
                var block = ReadBlock(image, bx, by);
                var saliency =
                    CalculateTrainingBlockSaliency(block);
                observedBlocks++;

                if (blocks.Count < maxBlocks)
                {
                    blocks.Add(block);
                    saliencyScores.Add(saliency);
                    continue;
                }

                /*
                 * Reservoir sampling:
                 * каждый блок полного набора имеет равную вероятность
                 * попасть в обучающую выборку.
                 */
                var replacementIndex =
                    random.NextInt64(observedBlocks);

                if (replacementIndex < maxBlocks)
                {
                    var targetIndex =
                        (int)replacementIndex;

                    if (saliency >
                        saliencyScores[targetIndex] *
                        (0.75f + 0.5f *
                            (float)random.NextDouble()))
                    {
                        blocks[targetIndex] = block;
                        saliencyScores[targetIndex] = saliency;
                    }
                }
            }
        }

        return blocks;
    }

    private static float[,,,] InitializePatternTable(
        IReadOnlyList<float[,,]> blocks,
        int patternCount,
        float ridge,
        int seed)
    {
        var random = new Random((ulong)seed);
        var initializationBlockIndices =
            SelectInitializationBlockIndices(
                blocks,
                patternCount,
                seed);
        var result = new float[
            patternCount,
            BasisCount,
            BlockSize,
            BlockSize];

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        {
            var weights = CreateInitialPattern(
                random,
                patternIndex,
                blocks[
                    initializationBlockIndices[
                        patternIndex]]);

            var block =
                blocks[
                    initializationBlockIndices[
                        patternIndex]];

            var colors = SolveColorsLeastSquares(
                block,
                weights,
                ridge);

            OptimizeTrainingPatternAdam(
                block,
                weights,
                colors,
                iterations: 64,
                learningRate: 0.04f,
                spatialRegularization: 0f);

            CopyPatternToTable(
                weights,
                result,
                patternIndex);
        }

        CanonicalizePatterns(result);

        return result;
    }

    private static int[] SelectInitializationBlockIndices(
        IReadOnlyList<float[,,]> blocks,
        int patternCount,
        int seed)
    {
        var random = new System.Random(seed);
        var selected = new int[patternCount];
        var blockCount = blocks.Count;
        var isSelected = new bool[blockCount];

        if (blockCount == 0)
            return selected;

        var features = new float[
            blockCount,
            PatternSearchFeatureCount];
        var featureBuffer = new float[
            PatternSearchFeatureCount];

        for (var blockIndex = 0;
             blockIndex < blockCount;
             blockIndex++)
        {
            BuildBlockSearchFeatures(
                blocks[blockIndex],
                featureBuffer);

            for (var featureIndex = 0;
                 featureIndex < PatternSearchFeatureCount;
                 featureIndex++)
            {
                features[
                    blockIndex,
                    featureIndex] =
                    featureBuffer[featureIndex];
            }
        }

        selected[0] = random.Next(blockCount);
        isSelected[selected[0]] = true;

        var minDistances = new float[blockCount];
        Array.Fill(
            minDistances,
            float.PositiveInfinity);

        for (var selectedCount = 1;
             selectedCount < patternCount;
             selectedCount++)
        {
            if (selectedCount >= blockCount)
            {
                selected[selectedCount] =
                    random.Next(blockCount);
                continue;
            }

            var previousSelected =
                selected[selectedCount - 1];
            var totalWeight = 0d;

            for (var blockIndex = 0;
                 blockIndex < blockCount;
                 blockIndex++)
            {
                if (isSelected[blockIndex])
                    continue;

                var distance =
                    CalculatePatternSearchFeatureDistanceSquared(
                        features,
                        blockIndex,
                        previousSelected);

                if (distance < minDistances[blockIndex])
                {
                    minDistances[blockIndex] = distance;
                }

                totalWeight +=
                    minDistances[blockIndex] +
                    1e-8f;
            }

            if (!(totalWeight > 0d))
            {
                var fallbackIndex = 0;

                while (fallbackIndex < blockCount &&
                       isSelected[fallbackIndex])
                {
                    fallbackIndex++;
                }

                selected[selectedCount] =
                    fallbackIndex < blockCount
                        ? fallbackIndex
                        : random.Next(blockCount);

                isSelected[
                    selected[selectedCount]] = true;
                continue;
            }

            var target =
                random.NextDouble() * totalWeight;
            var prefix = 0d;
            var nextIndex = blockCount - 1;

            for (var blockIndex = 0;
                 blockIndex < blockCount;
                 blockIndex++)
            {
                if (isSelected[blockIndex])
                    continue;

                prefix +=
                    minDistances[blockIndex] +
                    1e-8f;

                if (prefix < target)
                    continue;

                nextIndex = blockIndex;
                break;
            }

            selected[selectedCount] = nextIndex;
            isSelected[nextIndex] = true;
        }

        return selected;
    }

    private static float CalculateTrainingBlockSaliency(
        float[,,] block)
    {
        Span<float> features =
            stackalloc float[PatternSearchFeatureCount];
        BuildBlockSearchFeatures(
            block,
            features);

        var energy = PatternTrainingSaliencyBias;

        for (var featureIndex = 0;
             featureIndex < PatternSearchFeatureCount;
             featureIndex++)
        {
            energy +=
                MathF.Abs(features[featureIndex]);
        }

        var alphaContrast = 0f;

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var alpha =
                block[x, y, 3];

            if (x + 1 < BlockSize)
            {
                alphaContrast +=
                    MathF.Abs(
                        alpha -
                        block[x + 1, y, 3]);
            }

            if (y + 1 < BlockSize)
            {
                alphaContrast +=
                    MathF.Abs(
                        alpha -
                        block[x, y + 1, 3]);
            }
        }

        return energy + 2f * alphaContrast;
    }

    private static float[,,] CreateInitialPattern(
        Random random,
        int patternIndex,
        float[,,]? block = null)
    {
        var weights = new float[
            BasisCount,
            BlockSize,
            BlockSize];

        var angle =
            patternIndex * MathF.PI *
            0.61803398875f;

        var directionX = MathF.Cos(angle);
        var directionY = MathF.Sin(angle);

        if (block is not null)
        {
            Span<float> blockFeatures =
                stackalloc float[
                    PatternSearchFeatureCount];

            BuildBlockSearchFeatures(
                block,
                blockFeatures);

            var directionLength =
                MathF.Sqrt(
                    blockFeatures[0] *
                    blockFeatures[0] +
                    blockFeatures[1] *
                    blockFeatures[1]);

            if (directionLength > 1e-5f)
            {
                directionX =
                    blockFeatures[0] /
                    directionLength;
                directionY =
                    blockFeatures[1] /
                    directionLength;
            }
        }

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            var nx =
                2f * x / (BlockSize - 1f) - 1f;

            var ny =
                2f * y / (BlockSize - 1f) - 1f;

            /*
             * Нулевой базис — постоянная составляющая.
             */
            weights[0, y, x] = 1f;

            if (BasisCount > 1)
            {
                /*
                 * Линейное направление.
                 */
                weights[1, y, x] =
                    nx * directionX +
                    ny * directionY;
            }

            if (BasisCount > 2)
            {
                /*
                 * Направление, перпендикулярное первому.
                 */
                weights[2, y, x] =
                    -nx * directionY +
                    ny * directionX;
            }

            if (BasisCount > 3)
            {
                /*
                 * Нелинейная компонента с небольшим шумом,
                 * чтобы разные паттерны не стартовали одинаково.
                 */
                var noise =
                    (float)(random.NextDouble() * 2.0 - 1.0);

                weights[3, y, x] =
                    0.5f * nx * ny +
                    0.1f * noise;
            }

            for (var basis = 4;
                 basis < BasisCount;
                 basis++)
            {
                weights[basis, y, x] =
                    0.1f *
                    (float)(
                        random.NextDouble() * 2.0 - 1.0);
            }
        }

        CanonicalizePattern(weights);

        return weights;
    }

    private static void AssignBlocksToPatterns(
        IReadOnlyList<float[,,]> blocks,
        float[,,,] patterns,
        int[] assignments,
        float[] errors,
        float ridge)
    {
        var patternCount = patterns.GetLength(0);

        Parallel.For(
            0,
            blocks.Count,
            blockIndex =>
            {
                var block = blocks[blockIndex];

                var bestPattern = -1;
                var bestError = float.PositiveInfinity;

                for (var patternIndex = 0;
                     patternIndex < patternCount;
                     patternIndex++)
                {
                    var colors =
                        SolveColorsLeastSquares(
                            block,
                            patterns,
                            patternIndex,
                            ridge);

                    var error =
                        CalculatePatternError(
                            block,
                            patterns,
                            patternIndex,
                            colors);

                    if (error >= bestError)
                        continue;

                    bestError = error;
                    bestPattern = patternIndex;
                }

                assignments[blockIndex] = bestPattern;
                errors[blockIndex] = bestError;
            });
    }

    private static void UpdatePatternsAdamW(
        IReadOnlyList<float[,,]> blocks,
        float[,,,] patterns,
        int[] assignments,
        PatternAdamState optimizer,
        float learningRate,
        float ridge,
        float spatialRegularization,
        float beta1,
        float beta2,
        float epsilon,
        float weightDecay,
        float gradientClip)
    {
        var patternCount = patterns.GetLength(0);

        /*
         * Один шаг Adam соответствует одному M-шагу кластеризации.
         */
        optimizer.NextStep();

        var step = optimizer.Step;

        var beta1Correction =
            1f - MathF.Pow(beta1, step);

        var beta2Correction =
            1f - MathF.Pow(beta2, step);

        /*
         * Паттерны независимы друг от друга после назначения блоков,
         * поэтому обновление можно распараллелить.
         */
        Parallel.For(
            0,
            patternCount,
            patternIndex =>
            {
                var gradient = new float[
                    BasisCount,
                    BlockSize,
                    BlockSize];

                var assignedCount = 0;

                for (var blockIndex = 0;
                     blockIndex < blocks.Count;
                     blockIndex++)
                {
                    if (assignments[blockIndex] != patternIndex)
                        continue;

                    assignedCount++;

                    var block = blocks[blockIndex];

                    var colors = SolveColorsLeastSquares(
                        block,
                        patterns,
                        patternIndex,
                        ridge);

                    AccumulatePatternGradient(
                        block,
                        patterns,
                        patternIndex,
                        colors,
                        gradient);
                }

                if (assignedCount == 0)
                    return;

                var inverseCount = 1f / assignedCount;

                /*
                 * Нулевой базис фиксирован и оптимизироваться не должен.
                 */
                for (var basis = 1;
                     basis < BasisCount;
                     basis++)
                for (var y = 0; y < BlockSize; y++)
                for (var x = 0; x < BlockSize; x++)
                {
                    var value =
                        patterns[patternIndex, basis, y, x];

                    /*
                     * AccumulatePatternGradient уже включает нормализацию
                     * по размеру блока, но не по числу назначенных блоков.
                     */
                    var dataGradient =
                        gradient[basis, y, x] *
                        inverseCount;

                    var smoothnessGradient =
                        spatialRegularization *
                        CalculateSpatialLaplacian(
                            patterns,
                            patternIndex,
                            basis,
                            x,
                            y);

                    var totalGradient =
                        dataGradient +
                        smoothnessGradient;

                    /*
                     * Global clipping здесь заменён на clipping каждого
                     * параметра. Для маленького паттерна 4x4 этого достаточно
                     * и не требует второго прохода по градиентам.
                     */
                    totalGradient = totalGradient.Clamp(-gradientClip, gradientClip);

                    ref var firstMoment =
                        ref optimizer.FirstMoment[
                            patternIndex,
                            basis,
                            y,
                            x];

                    ref var secondMoment =
                        ref optimizer.SecondMoment[
                            patternIndex,
                            basis,
                            y,
                            x];

                    firstMoment =
                        beta1 * firstMoment +
                        (1f - beta1) * totalGradient;

                    secondMoment =
                        beta2 * secondMoment +
                        (1f - beta2) *
                        totalGradient *
                        totalGradient;

                    var correctedFirstMoment =
                        firstMoment / beta1Correction;

                    var correctedSecondMoment =
                        secondMoment / beta2Correction;

                    var adaptiveUpdate =
                        correctedFirstMoment /
                        (
                            MathF.Sqrt(correctedSecondMoment) +
                            epsilon
                        );

                    /*
                     * AdamW: weight decay применяется отдельно от градиента.
                     * Это не даёт моментам Adam накапливать регуляризацию.
                     */
                    value *= 1f - learningRate * weightDecay;

                    value -=
                        learningRate *
                        adaptiveUpdate;

                    patterns[
                        patternIndex,
                        basis,
                        y,
                        x] = value.Clamp(-4f, 4f);
                }

                for (var y = 0; y < BlockSize; y++)
                for (var x = 0; x < BlockSize; x++)
                {
                    patterns[
                        patternIndex,
                        0,
                        y,
                        x] = 1f;
                }
            });
    }



    private static void AccumulatePatternGradient(
        float[,,] block,
        float[,,,] patterns,
        int patternIndex,
        float[,] colors,
        float[,,] gradient)
    {
        var normalization =
            2f /
            (BlockSize * BlockSize * ChannelCount);

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            Span<float> reconstructed =
                stackalloc float[ChannelCount];

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            {
                var weight =
                    patterns[patternIndex, basis, y, x];

                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    reconstructed[channel] +=
                        weight * colors[basis, channel];
                }
            }

            for (var channel = 0;
                 channel < ChannelCount;
                 channel++)
            {
                var error =
                    reconstructed[channel] -
                    block[x, y, channel];

                /*
                 * RGB-компоненты прозрачных пикселей почти не влияют
                 * на видимый результат.
                 */
                var importance =
                    channel == 3
                        ? 1f
                        : 0.05f +
                          0.95f * block[x, y, 3];

                for (var basis = 1;
                     basis < BasisCount;
                     basis++)
                {
                    gradient[basis, y, x] +=
                        normalization *
                        importance *
                        error *
                        colors[basis, channel];
                }
            }
        }
    }

    private static float CalculateSpatialLaplacian(
        float[,,] pattern,
        int basis,
        int x,
        int y)
    {
        var center = pattern[basis, y, x];

        var sum = 0f;
        var count = 0;

        if (x > 0)
        {
            sum += pattern[basis, y, x - 1];
            count++;
        }

        if (x + 1 < BlockSize)
        {
            sum += pattern[basis, y, x + 1];
            count++;
        }

        if (y > 0)
        {
            sum += pattern[basis, y - 1, x];
            count++;
        }

        if (y + 1 < BlockSize)
        {
            sum += pattern[basis, y + 1, x];
            count++;
        }

        return count == 0
            ? 0f
            : count * center - sum;
    }

    private static float CalculateSpatialLaplacian(
        float[,,,] patterns,
        int patternIndex,
        int basis,
        int x,
        int y)
    {
        var center =
            patterns[patternIndex, basis, y, x];

        var sum = 0f;
        var count = 0;

        if (x > 0)
        {
            sum += patterns[
                patternIndex,
                basis,
                y,
                x - 1];

            count++;
        }

        if (x + 1 < BlockSize)
        {
            sum += patterns[
                patternIndex,
                basis,
                y,
                x + 1];

            count++;
        }

        if (y > 0)
        {
            sum += patterns[
                patternIndex,
                basis,
                y - 1,
                x];

            count++;
        }

        if (y + 1 < BlockSize)
        {
            sum += patterns[
                patternIndex,
                basis,
                y + 1,
                x];

            count++;
        }

        return count == 0
            ? 0f
            : count * center - sum;
    }

    private static float[,] SolveColorsLeastSquares(
        float[,,] block,
        float[,,,] patterns,
        int patternIndex,
        float ridge)
    {
        var weights = new float[
            BasisCount,
            BlockSize,
            BlockSize];

        for (var basis = 0;
             basis < BasisCount;
             basis++)
        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            weights[basis, y, x] =
                patterns[patternIndex, basis, y, x];
        }

        return SolveColorsLeastSquares(
            block,
            weights,
            ridge);
    }

    private static float[,] SolveColorsLeastSquares(
        float[,,] block,
        float[,,] weights,
        float ridge)
    {
        var gram = new float[
            BasisCount,
            BasisCount];

        var rhs = new float[
            BasisCount,
            ChannelCount];

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            for (var i = 0; i < BasisCount; i++)
            {
                var wi = weights[i, y, x];

                for (var j = 0;
                     j < BasisCount;
                     j++)
                {
                    gram[i, j] +=
                        wi * weights[j, y, x];
                }

                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    rhs[i, channel] +=
                        wi * block[x, y, channel];
                }
            }
        }

        for (var basis = 0;
             basis < BasisCount;
             basis++)
        {
            gram[basis, basis] += ridge;
        }

        var colors = new float[
            BasisCount,
            ChannelCount];

        for (var channel = 0;
             channel < ChannelCount;
             channel++)
        {
            var vector = new float[BasisCount];

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            {
                vector[basis] =
                    rhs[basis, channel];
            }

            var solution =
                SolveLinearSystem(gram, vector);

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            {
                /*
                 * Текущий формат MLI сохраняет цвета без знака,
                 * поэтому базисные цвета ограничиваются [0, 1].
                 */
                colors[basis, channel] = solution[basis].Clamp(0f, 1f);
            }
        }

        return colors;
    }

    private static float CalculatePatternError(
        float[,,] block,
        float[,,,] patterns,
        int patternIndex,
        float[,] colors)
    {
        var error = 0f;
        var divisor = 0f;

        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            for (var channel = 0;
                 channel < ChannelCount;
                 channel++)
            {
                var reconstructed = 0f;

                for (var basis = 0;
                     basis < BasisCount;
                     basis++)
                {
                    reconstructed +=
                        patterns[
                            patternIndex,
                            basis,
                            y,
                            x] *
                        colors[basis, channel];
                }

                reconstructed = reconstructed.Clamp(0f, 1f);

                var difference =
                    reconstructed -
                    block[x, y, channel];

                var importance =
                    channel == 3
                        ? 1f
                        : 0.05f +
                          0.95f * block[x, y, 3];

                error +=
                    difference *
                    difference *
                    importance;

                divisor += importance;
            }
        }

        return divisor > 0f
            ? error / divisor
            : 0f;
    }

    private static void OptimizeTrainingPattern(
        float[,,] block,
        float[,,] weights,
        float[,] colors,
        int iterations,
        float learningRate,
        float spatialRegularization)
    {
        var colorGradient =
            new float[BasisCount, ChannelCount];

        var weightGradient =
            new float[
                BasisCount,
                BlockSize,
                BlockSize];

        for (var iteration = 0;
             iteration < iterations;
             iteration++)
        {
            Array.Clear(colorGradient);
            Array.Clear(weightGradient);

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
            {
                Span<float> reconstructed =
                    stackalloc float[ChannelCount];

                for (var basis = 0;
                     basis < BasisCount;
                     basis++)
                {
                    var weight = weights[basis, y, x];

                    for (var channel = 0;
                         channel < ChannelCount;
                         channel++)
                    {
                        reconstructed[channel] +=
                            weight * colors[basis, channel];
                    }
                }

                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    var error =
                        reconstructed[channel] -
                        block[x, y, channel];

                    for (var basis = 0;
                         basis < BasisCount;
                         basis++)
                    {
                        colorGradient[basis, channel] +=
                            error * weights[basis, y, x];

                        if (basis != 0)
                        {
                            weightGradient[basis, y, x] +=
                                error * colors[basis, channel];
                        }
                    }
                }
            }

            var step =
                learningRate /
                MathF.Sqrt(iteration + 1f);

            var normalization =
                2f /
                (BlockSize * BlockSize * ChannelCount);

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            {
                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    colors[basis, channel] -=
                        step *
                        normalization *
                        colorGradient[basis, channel];

                    colors[basis, channel] = colors[basis, channel].Clamp(0f, 1f);
                }

                if (basis == 0)
                    continue;

                for (var y = 0; y < BlockSize; y++)
                for (var x = 0; x < BlockSize; x++)
                {
                    weights[basis, y, x] -=
                        step *
                        normalization *
                        weightGradient[basis, y, x];

                    weights[basis, y, x] = weights[basis, y, x].Clamp(-4f, 4f);
                }
            }

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
                weights[0, y, x] = 1f;

            CanonicalizePattern(weights);
        }
    }

    private static void OptimizeTrainingPatternAdam(
        float[,,] block,
        float[,,] weights,
        float[,] colors,
        int iterations,
        float learningRate,
        float spatialRegularization,
        float beta1 = 0.9f,
        float beta2 = 0.999f,
        float epsilon = 1e-8f)
    {
        var colorGradient =
            new float[BasisCount, ChannelCount];

        var weightGradient =
            new float[BasisCount, BlockSize, BlockSize];

        var colorFirstMoment =
            new float[BasisCount, ChannelCount];

        var colorSecondMoment =
            new float[BasisCount, ChannelCount];

        var weightFirstMoment =
            new float[BasisCount, BlockSize, BlockSize];

        var weightSecondMoment =
            new float[BasisCount, BlockSize, BlockSize];

        var normalization =
            2f /
            (BlockSize * BlockSize * ChannelCount);

        for (var iteration = 1;
             iteration <= iterations;
             iteration++)
        {
            Array.Clear(colorGradient);
            Array.Clear(weightGradient);

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
            {
                Span<float> reconstructed =
                    stackalloc float[ChannelCount];

                for (var basis = 0;
                     basis < BasisCount;
                     basis++)
                {
                    var weight =
                        weights[basis, y, x];

                    for (var channel = 0;
                         channel < ChannelCount;
                         channel++)
                    {
                        reconstructed[channel] +=
                            weight *
                            colors[basis, channel];
                    }
                }

                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    var error =
                        reconstructed[channel] -
                        block[x, y, channel];

                    var importance =
                        channel == 3
                            ? 1f
                            : 0.05f +
                              0.95f * block[x, y, 3];

                    for (var basis = 0;
                         basis < BasisCount;
                         basis++)
                    {
                        colorGradient[basis, channel] +=
                            normalization *
                            importance *
                            error *
                            weights[basis, y, x];

                        if (basis != 0)
                        {
                            weightGradient[basis, y, x] +=
                                normalization *
                                importance *
                                error *
                                colors[basis, channel];
                        }
                    }
                }
            }

            var beta1Correction =
                1f - MathF.Pow(beta1, iteration);

            var beta2Correction =
                1f - MathF.Pow(beta2, iteration);

            for (var basis = 0;
                 basis < BasisCount;
                 basis++)
            {
                for (var channel = 0;
                     channel < ChannelCount;
                     channel++)
                {
                    var gradient =
                        colorGradient[basis, channel];

                    colorFirstMoment[basis, channel] =
                        beta1 *
                        colorFirstMoment[basis, channel] +
                        (1f - beta1) *
                        gradient;

                    colorSecondMoment[basis, channel] =
                        beta2 *
                        colorSecondMoment[basis, channel] +
                        (1f - beta2) *
                        gradient *
                        gradient;

                    var correctedFirst =
                        colorFirstMoment[basis, channel] /
                        beta1Correction;

                    var correctedSecond =
                        colorSecondMoment[basis, channel] /
                        beta2Correction;

                    colors[basis, channel] -=
                        learningRate *
                        correctedFirst /
                        (
                            MathF.Sqrt(correctedSecond) +
                            epsilon
                        );

                    colors[basis, channel] = colors[basis, channel].Clamp(0f, 1f);
                }

                if (basis == 0)
                    continue;

                for (var y = 0; y < BlockSize; y++)
                for (var x = 0; x < BlockSize; x++)
                {
                    var gradient =
                        weightGradient[basis, y, x];

                    if (spatialRegularization != 0f)
                    {
                        gradient +=
                            spatialRegularization *
                            CalculateSpatialLaplacian(
                                weights,
                                basis,
                                x,
                                y);
                    }

                    weightFirstMoment[basis, y, x] =
                        beta1 *
                        weightFirstMoment[basis, y, x] +
                        (1f - beta1) *
                        gradient;

                    weightSecondMoment[basis, y, x] =
                        beta2 *
                        weightSecondMoment[basis, y, x] +
                        (1f - beta2) *
                        gradient *
                        gradient;

                    var correctedFirst =
                        weightFirstMoment[basis, y, x] /
                        beta1Correction;

                    var correctedSecond =
                        weightSecondMoment[basis, y, x] /
                        beta2Correction;

                    weights[basis, y, x] -=
                        learningRate *
                        correctedFirst /
                        (
                            MathF.Sqrt(correctedSecond) +
                            epsilon
                        );

                    weights[basis, y, x] = weights[basis, y, x].Clamp(-4f, 4f);
                }
            }

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
                weights[0, y, x] = 1f;
        }

        CanonicalizePattern(weights);
    }

    private static void ReinitializeEmptyPatterns(
        IReadOnlyList<float[,,]> blocks,
        float[,,,] patterns,
        int[] assignments,
        float[] assignmentErrors,
        float ridge,
        int seed,
        PatternAdamState? optimizer = null)
    {
        var patternCount = patterns.GetLength(0);
        var counts = new int[patternCount];

        for (var i = 0; i < assignments.Length; i++)
        {
            var assignment = assignments[i];

            if ((uint)assignment < (uint)patternCount)
                counts[assignment]++;
        }

        var candidates =
            Enumerable.Range(0, blocks.Count)
                .OrderByDescending(i => assignmentErrors[i])
                .ToArray();

        var candidateIndex = 0;
        var random = new Random((ulong)seed);

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        {
            if (counts[patternIndex] != 0)
                continue;

            var blockIndex =
                candidateIndex < candidates.Length
                    ? candidates[candidateIndex++]
                    : random.NextInt(blocks.Count);

            var weights =
                CreateInitialPattern(
                    random,
                    patternIndex);

            var colors =
                SolveColorsLeastSquares(
                    blocks[blockIndex],
                    weights,
                    ridge);

            OptimizeTrainingPatternAdam(
                blocks[blockIndex],
                weights,
                colors,
                iterations: 64,
                learningRate: 0.04f,
                spatialRegularization: 0f);

            CopyPatternToTable(
                weights,
                patterns,
                patternIndex);

            optimizer?.ResetPattern(patternIndex);
        }
    }

    private static void ReinitializeDuplicatePatterns(
        IReadOnlyList<float[,,]> blocks,
        float[,,,] patterns,
        int[] assignments,
        float[] assignmentErrors,
        float ridge,
        int seed,
        PatternAdamState? optimizer = null)
    {
        var patternCount = patterns.GetLength(0);

        if (patternCount <= 1)
            return;

        var counts = new int[patternCount];

        for (var i = 0; i < assignments.Length; i++)
        {
            var assignment = assignments[i];

            if ((uint)assignment < (uint)patternCount)
                counts[assignment]++;
        }

        var features =
            BuildPatternSearchFeatures(patterns);
        var nearestDistances =
            new float[patternCount];
        var duplicateCandidates =
            new List<(int patternIndex, float distance, int count)>(
                patternCount);

        Array.Fill(
            nearestDistances,
            float.PositiveInfinity);

        for (var left = 0;
             left < patternCount;
             left++)
        for (var right = left + 1;
             right < patternCount;
             right++)
        {
            var distance =
                CalculatePatternSearchFeatureDistanceSquared(
                    features,
                    left,
                    right);

            if (distance < nearestDistances[left])
                nearestDistances[left] = distance;

            if (distance < nearestDistances[right])
                nearestDistances[right] = distance;
        }

        for (var patternIndex = 0;
             patternIndex < patternCount;
             patternIndex++)
        {
            duplicateCandidates.Add((
                patternIndex,
                nearestDistances[patternIndex],
                counts[patternIndex]));
        }

        duplicateCandidates.Sort(
            (left, right) =>
            {
                var distanceCompare =
                    left.distance.CompareTo(
                        right.distance);

                if (distanceCompare != 0)
                    return distanceCompare;

                return left.count.CompareTo(
                    right.count);
            });

        var duplicateCount =
            int.Max(
                1,
                (int)MathF.Round(
                    patternCount *
                    PatternTrainingDuplicateFraction));

        var blockCandidates =
            Enumerable.Range(0, blocks.Count)
                .OrderByDescending(
                    i => assignmentErrors[i] +
                         0.05f *
                         CalculateTrainingBlockSaliency(
                             blocks[i]))
                .ToArray();

        var usedPatterns = new bool[patternCount];
        var candidateBlockIndex = 0;
        var random = new Random((ulong)seed);
        var reinitializedCount = 0;

        for (var i = 0;
             i < duplicateCandidates.Count &&
             reinitializedCount < duplicateCount;
             i++)
        {
            var candidate =
                duplicateCandidates[i];

            if (usedPatterns[candidate.patternIndex] ||
                !float.IsFinite(candidate.distance))
            {
                continue;
            }

            var blockIndex =
                candidateBlockIndex <
                blockCandidates.Length
                    ? blockCandidates[
                        candidateBlockIndex++]
                    : random.NextInt(blocks.Count);

            var weights =
                CreateInitialPattern(
                    random,
                    candidate.patternIndex,
                    blocks[blockIndex]);

            var colors =
                SolveColorsLeastSquares(
                    blocks[blockIndex],
                    weights,
                    ridge);

            OptimizeTrainingPatternAdam(
                blocks[blockIndex],
                weights,
                colors,
                iterations: 64,
                learningRate: 0.04f,
                spatialRegularization: 0f);

            CopyPatternToTable(
                weights,
                patterns,
                candidate.patternIndex);

            optimizer?.ResetPattern(
                candidate.patternIndex);

            usedPatterns[
                candidate.patternIndex] = true;
            reinitializedCount++;
        }
    }

    private static void CanonicalizePatterns(
        float[,,,] patterns)
    {
        for (var patternIndex = 0;
             patternIndex < patterns.GetLength(0);
             patternIndex++)
        {
            /*
             * Базовый слой всегда является константой.
             */
            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
                patterns[patternIndex, 0, y, x] = 1f;

            for (var basis = 1;
                 basis < BasisCount;
                 basis++)
            {
                var mean = 0f;

                for (var y = 0; y < BlockSize; y++)
                for (var x = 0; x < BlockSize; x++)
                {
                    mean +=
                        patterns[
                            patternIndex,
                            basis,
                            y,
                            x];
                }

                mean /= BlockSize * BlockSize;

                var squareSum = 0f;

                for (var y = 0; y < BlockSize; y++)
                for (var x = 0; x < BlockSize; x++)
                {
                    var centered =
                        patterns[
                            patternIndex,
                            basis,
                            y,
                            x] -
                        mean;

                    patterns[
                        patternIndex,
                        basis,
                        y,
                        x] = centered;

                    squareSum += centered * centered;
                }

                var rms =
                    MathF.Sqrt(
                        squareSum /
                        (BlockSize * BlockSize));

                if (rms < 1e-6f)
                    continue;

                for (var y = 0; y < BlockSize; y++)
                for (var x = 0; x < BlockSize; x++)
                {
                    patterns[
                        patternIndex,
                        basis,
                        y,
                        x] /= rms;
                }
            }
        }
    }

    private static void CanonicalizePattern(
        float[,,] pattern)
    {
        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
            pattern[0, y, x] = 1f;

        for (var basis = 1;
             basis < BasisCount;
             basis++)
        {
            var mean = 0f;

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
                mean += pattern[basis, y, x];

            mean /= BlockSize * BlockSize;

            var squareSum = 0f;

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
            {
                pattern[basis, y, x] -= mean;

                squareSum +=
                    pattern[basis, y, x] *
                    pattern[basis, y, x];
            }

            var rms =
                MathF.Sqrt(
                    squareSum /
                    (BlockSize * BlockSize));

            if (rms < 1e-6f)
                continue;

            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
                pattern[basis, y, x] /= rms;
        }
    }

    private static void CopyPatternToTable(
        float[,,] source,
        float[,,,] destination,
        int patternIndex)
    {
        for (var basis = 0;
             basis < BasisCount;
             basis++)
        for (var y = 0; y < BlockSize; y++)
        for (var x = 0; x < BlockSize; x++)
        {
            destination[
                patternIndex,
                basis,
                y,
                x] = source[basis, y, x];
        }
    }

    /// <summary>
    /// Состояние AdamW для таблицы паттернов.
    /// Массивы имеют размерность [pattern, basis, y, x].
    /// </summary>
    private sealed class PatternAdamState
    {
        public float[,,,] FirstMoment { get; }
        public float[,,,] SecondMoment { get; }

        public int Step { get; private set; }

        public PatternAdamState(
            int patternCount,
            int basisCount,
            int blockSize)
        {
            FirstMoment = new float[
                patternCount,
                basisCount,
                blockSize,
                blockSize];

            SecondMoment = new float[
                patternCount,
                basisCount,
                blockSize,
                blockSize];
        }

        public void NextStep()
        {
            Step++;
        }

        /// <summary>
        /// Сбрасывает накопленное состояние одного паттерна.
        /// Требуется после переинициализации пустого кластера.
        /// </summary>
        public void ResetPattern(int patternIndex)
        {
            for (var basis = 0; basis < BasisCount; basis++)
            for (var y = 0; y < BlockSize; y++)
            for (var x = 0; x < BlockSize; x++)
            {
                FirstMoment[patternIndex, basis, y, x] = 0f;
                SecondMoment[patternIndex, basis, y, x] = 0f;
            }
        }
    }
}
