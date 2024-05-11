using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using IgdrasilEngine.Engine.Objects.Components;
using IgdrasilEngine.Engine.Render.Components;
using IgdrasilEngine.Engine.UI.Components;
using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace IgdrasilEngine.Engine.UI.Systems;

public class TextFieldController : ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        var field = entity.GetFirstComponent<TextField>();
        if (field == null) return;
        var text = entity.GetFirstComponent<TextRenderData>();
        if (text == null) return;
        var transform = entity.GetFirstComponent<Objects.Components.Transform>();
        if (transform == null) return;

        if (Input.GetKeyDown(Keys.Enter)
            || Input.GetKeyDown(Keys.Escape))
            EditEnd(field);
        if (field.Edit)
        {
            if (Input.GetKey(Keys.Backspace))
            {
                if (field.Time > 0.1)
                {
                    field.Text = field.Text[..^1];
                    field.Time = 0;
                }
                else field.Time += deltaTime;
                field.OnTextEdited.Invoke(field.Text);
            }
            else if (Input.IsCharKey())
            {
                field.Text += Input.GetKeyChar();
                field.OnTextEdited.Invoke(field.Text);
            }
            text.Text = field.Text;
        }


        if (!Input.GetButtonDown(MouseButton.Left)) return;
       var t = transform.ToMatrix().Inverted();
        var point = t * new Vector3(
            Input.GetAxis(Properties.Get<string>("ScreenX")!),
            Input.GetAxis(Properties.Get<string>("ScreenY")!),
            1);

        var size = text.GetDrawableSize();
        if (point.X <= size.Min.X || point.X >= size.Max.X || point.Y <= size.Min.Y || point.Y >= size.Max.Y)
        {
            EditEnd(field);
            return;
        }

        EditStart(field);
    }

    private void EditEnd(TextField field)
    {
        field.Edit = false;
        field.OnEditEnd.Invoke();
    }

    private void EditStart(TextField field)
    {
        field.Edit = true;
        field.OnEditStart.Invoke();
    }
}