---
title: Векторы и кватернионы
description: Типы FVector/DVector/HVector/IVector/LVector и кватернионы IgdrasilMath
order: 1
---

## Что входит
- FVector2/3/4 — float-вектора для real-time.
- DVector2/3/4 — double для точных расчётов.
- HVector2/3/4 — half для буферов и сеток.
- IVector*/LVector* — целочисленные вектора для индексов и дискретной геометрии.
- FQuaternion/DQuaternion — повороты без gimbal lock.

## Базовые операции
```csharp
var a = new FVector3(1, 2, 3);
var b = new FVector3(4, 0, -1);
var n = FVector3.Normalize(a + b);
var dot = FVector3.Dot(a, b);
var cross = FVector3.Cross(a, b);
var refl = a.Reflect(FVector3.UnitY);
```

## Кватернионы
```csharp
var q = new FQuaternion(FVector3.UnitY, MathF.PI * 0.5f); // ось + угол в радианах
var rotated = new FVector3(1, 0, 0) * q; // поворот вектора через умножение
var swing = FQuaternion.Slerp(FQuaternion.Identity, q, 0.25f); // плавная интерполяция
var root = FQuaternion.Pow(q, 0.5f); // «корень» от поворота через Exp/Log/Pow
```
Что есть в API: `Length/LengthSquared`, `Сonjugate`, `Inverse`, линейная `Lerp`, сферическая `Slerp`, а также `Exp/Log/Pow` для работы в логарифмическом пространстве. Все интерполяции ожидают нормализованные кватернионы, при необходимости приведите длину вручную (`var n = q.Length; var qn = new FQuaternion(q.X / n, q.Y / n, q.Z / n, q.W / n);`).

## Практика
- Используйте F* для геймплея/рендера, D* для редакторских вычислений, H* для плотных массивов.
- Нормализуйте кватернионы после цепочек умножений.
- Для отражения вектора от плоскости есть `Reflect` в `MathUtils` и у FVector.

---
© 2026 Igdrasil Project. Все права защищены.
