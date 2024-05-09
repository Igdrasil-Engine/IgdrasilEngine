using IgdrasilEngine.Engine.Components.Render;
using IgdrasilEngine.Engine.Components.UI;
using IgdrasilEngine.Engine.ECS;
using IgdrasilEngine.Engine.Events;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace IgdrasilEngine.Engine.Systems.UI;

public class TextFieldController : ECS.System
{
    public override void Update(Entity entity, float deltaTime)
    {
        var field = entity.GetFirstComponent<TextField>();
        if (field == null) return;
        var text = entity.GetFirstComponent<TextRenderData>();
        if (text == null) return;
        var transform = entity.GetFirstComponent<Components.Transform>();
        if (transform == null) return;

        if (Input.GetKeyDown(Keyboard.Key.Enter)
            || Input.GetKeyDown(Keyboard.Key.Escape))
            EditEnd(field);
        if (field.Edit)
        {
            if (Input.GetKey(Keyboard.Key.Backspace))
            {
                if (field.Time > 0.1)
                {
                    text.Text = text.Text[..^1];
                    field.Time = 0;
                }
                else field.Time += deltaTime;
                field.OnTextEdited.Invoke(text.Text);
            }
            else if (Input.IsCharKey())
            {
                text.Text += Input.GetKeyChar();
                field.OnTextEdited.Invoke(text.Text);
            }
        }


        if (!Input.GetButtonDown(Mouse.Button.Left)) return;
        var t = Transform.Identity;
        t.Combine(text.RenderStates.Transform);
        transform.Apply(ref t);
        t = t.GetInverse();
        var point = t.TransformPoint(new Vector2f(
            Input.GetAxis(Properties.Get<string>("ScreenX")!),
            Input.GetAxis(Properties.Get<string>("ScreenY")!)
        ));

        var size = text.GetDrawableSize();
        if (point.X <= 0 || point.X >= size.X || point.Y <= 0 || point.Y >= size.Y)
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