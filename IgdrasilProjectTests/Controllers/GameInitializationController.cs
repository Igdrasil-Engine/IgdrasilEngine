using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Input.Actions;
using IgdrasilEngine.Engine.Input.Bindings.Gamepad;
using IgdrasilEngine.Engine.Input.Bindings.Keyboard;
using IgdrasilEngine.Engine.Input.Bindings.Mouse;
using IgdrasilEngine.Engine.Input.Bindings.Other;
using IgdrasilEngine.Engine.Input.Interactions;
using IgdrasilEngine.Engine.Mathematics.Vectors;
using IgdrasilEngine.Engine.SceneManagement;
using Silk.NET.Input;
using Key = Silk.NET.Input.Key;

namespace IgdrasilProjectTests.Controllers;

public class GameInitializationController : IgdrasilEngine.Engine.ECS.System
{
    public override void OnStartScene()
    {
        if (InputSystem.ActiveInputSystem != null) return;
        for (var i = 0; i < InputSystem.KeyboardCount; i++) InputSystem.SelectKeyboard(i);
        for (var i = 0; i < InputSystem.MouseCount; i++) InputSystem.SelectMouse(i);
        for (var i = 0; i < InputSystem.GamepadCount; i++) InputSystem.SelectGamepad(i);
        InputSystem.ActiveMappings.Add("Keyboard & Mouse");
        InputSystem.ActiveMappings.Add("Gamepad");
        var system = new InputSystem();

        // TODO: Fix binding concurrency
        var movement = new ValueAction<FVector2>(new SimpleInteraction<FVector2>());
        movement.AddBinding("Keyboard & Mouse",
            new Vector2Combinator(
                new AxisCombinator(
                    new KeyboardKeyBinding(Key.A),
                    new KeyboardKeyBinding(Key.D)
                ),
                new AxisCombinator(
                    new KeyboardKeyBinding(Key.S),
                    new KeyboardKeyBinding(Key.W)
                ),
                true
            )
        );
        movement.AddBinding("Gamepad", new GamepadThumbstickBinding(0)
        {
            ThumbstickThreshold = 1e-1f,
        });
        system.AddAction("Movement", movement);

      

        var pointer = new VirtualPointer
        {
            Speed = 1,
            DirectionBinding = new GamepadThumbstickBinding(1)
            {
                ThumbstickThreshold = 1e-1f,
            },
            PositionBinding = new MouseMoveBinding()
        };
        if (!SceneManager.Current.Collections.ContainsKey("_static_handlers"))
            SceneManager.Current.Collections["_static_handlers"] = new Collection();
        SceneManager.Current.Collections["_static_handlers"].Systems.Add(pointer);
        
        
        var actionPosition = new ValueAction<FVector2>(new SimpleInteraction<FVector2>());
        actionPosition.AddBinding("Keyboard & Mouse", pointer);
        actionPosition.AddBinding("Gamepad", pointer);
        system.AddAction("Cursor", actionPosition);
        
        var lmbAction = new ValueAction<FVector2>(new SimpleInteraction<FVector2>(), true);
        lmbAction.AddBinding("Keyboard & Mouse", new OnPressDataBinding<FVector2>
        {
            ClickBinding = new MouseButtonBinding(MouseButton.Left),
            ValueBinding = pointer
        });
        lmbAction.AddBinding("Gamepad",
            new OnClickDataBinding<FVector2>
            {
                ClickBinding = new GamepadButtonBinding(button =>
                    {
                        Console.WriteLine(button.Name);
                        return button.Index == 0;
                    }
                ),
                ValueBinding = pointer
            }
        );
        system.AddAction("LMB", lmbAction);
        
        var rmbAction = new ValueAction<FVector2>(new SimpleInteraction<FVector2>(), true);
        rmbAction.AddBinding("Keyboard & Mouse", new OnPressDataBinding<FVector2>
        {
            ClickBinding = new MouseButtonBinding(MouseButton.Right),
            ValueBinding = pointer
        });
        rmbAction.AddBinding("Gamepad",
            new OnClickDataBinding<FVector2>
            {
                ClickBinding = new GamepadButtonBinding(button =>
                    {
                        Console.WriteLine(button.Name);
                        return button.Index == 1;
                    }
                ),
                ValueBinding = pointer
            }
        );
        system.AddAction("RMB", rmbAction);
        
        var zoom = new ValueAction<float>(new SimpleInteraction<float>(), true);
        zoom.AddBinding("Keyboard & Mouse", new Vector2Splitter
        {
            Type = Vector2Splitter.SelectorType.Y,
            VectorBinding = new MouseScrollBinding()
        });
        zoom.AddBinding("Gamepad", new GamepadTriggerBinding(0));
        system.AddAction("Zoom", zoom);
        InputSystem.ActiveInputSystem = system;
    }
}