using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Notchify.Core;

namespace Notchify.Views;

/// <summary>Four short first-run scenes rendered inside the notch capsule, never in a separate window.</summary>
public partial class FirstRunView : UserControl
{
    private readonly DispatcherTimer _welcomeTimer = new() { Interval = TimeSpan.FromMilliseconds(1500) };
    private readonly DispatcherTimer _finishTimer = new() { Interval = TimeSpan.FromMilliseconds(1050) };
    private UIElement? _activeScene;
    private bool _transitioning;

    public event Action<string, bool, bool, bool>? Completed;

    public FirstRunView()
    {
        InitializeComponent();
        _activeScene = WelcomeScene;
        Loaded += FirstRunView_Loaded;
        _welcomeTimer.Tick += async (_, _) =>
        {
            _welcomeTimer.Stop();
            await ShowScene(NameScene);
            NameInput.Focus();
            Keyboard.Focus(NameInput);
        };
        _finishTimer.Tick += (_, _) =>
        {
            _finishTimer.Stop();
            Completed?.Invoke(NameInput.Text.Trim(), StartupToggle.IsChecked == true,
                ClipboardToggle.IsChecked == true, DragDropToggle.IsChecked == true);
        };
    }

    private void FirstRunView_Loaded(object sender, RoutedEventArgs e)
    {
        Loaded -= FirstRunView_Loaded;
        var rise = new TranslateTransform(0, 6);
        WelcomeText.RenderTransform = rise;
        WelcomeText.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(220))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        });
        rise.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(6, 0, TimeSpan.FromMilliseconds(220))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        });
        _welcomeTimer.Start();
    }

    private void NameInput_TextChanged(object sender, TextChangedEventArgs e) =>
        ContinueName.Visibility = string.IsNullOrWhiteSpace(NameInput.Text) ? Visibility.Collapsed : Visibility.Visible;

    private void NameInput_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || string.IsNullOrWhiteSpace(NameInput.Text)) return;
        e.Handled = true;
        _ = ContinueFromName();
    }

    private void ContinueName_Click(object sender, RoutedEventArgs e) => _ = ContinueFromName();

    private async Task ContinueFromName()
    {
        if (_transitioning || string.IsNullOrWhiteSpace(NameInput.Text)) return;
        StartupToggle.IsChecked = SettingsStore.Current.Behavior.StartWithWindows;
        ClipboardToggle.IsChecked = SettingsStore.Current.Modules.FirstOrDefault(m => m.Id == "clipboard")?.Enabled ?? true;
        DragDropToggle.IsChecked = SettingsStore.Current.Behavior.EnableDragDrop;
        await ShowScene(OptionsScene);
    }

    private async void ContinueOptions_Click(object sender, RoutedEventArgs e)
    {
        if (_transitioning) return;
        AllSetText.Text = $"All set, {NameInput.Text.Trim()}.";
        await ShowScene(CompleteScene);
        AnimateCheckmark();
        _finishTimer.Start();
    }

    private void AnimateCheckmark()
    {
        Checkmark.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        });
        if (Checkmark.RenderTransform is not ScaleTransform scale) return;
        var pop = new BackEase { Amplitude = 0.18, EasingMode = EasingMode.EaseOut };
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.65, 1, TimeSpan.FromMilliseconds(230)) { EasingFunction = pop });
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.65, 1, TimeSpan.FromMilliseconds(230)) { EasingFunction = pop });
    }

    private async Task ShowScene(UIElement next)
    {
        if (_activeScene == next || _transitioning) return;
        _transitioning = true;
        const int durationMs = 210;
        var previous = _activeScene;
        next.Visibility = Visibility.Visible;
        next.Opacity = 0;
        next.RenderTransform = new TranslateTransform(0, 7);
        next.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(durationMs))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        });
        if (next.RenderTransform is TranslateTransform inTransform)
            inTransform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(7, 0, TimeSpan.FromMilliseconds(durationMs))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
            });
        if (previous != null)
        {
            previous.BeginAnimation(OpacityProperty, new DoubleAnimation(previous.Opacity, 0, TimeSpan.FromMilliseconds(durationMs))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn },
            });
            if (previous.RenderTransform is not TranslateTransform outTransform)
                previous.RenderTransform = outTransform = new TranslateTransform();
            outTransform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0, -7, TimeSpan.FromMilliseconds(durationMs))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn },
            });
        }
        await Task.Delay(durationMs + 20);
        if (previous != null)
        {
            previous.Visibility = Visibility.Collapsed;
            previous.BeginAnimation(OpacityProperty, null);
            previous.Opacity = 1;
            previous.RenderTransform = Transform.Identity;
        }
        next.BeginAnimation(OpacityProperty, null);
        next.Opacity = 1;
        next.RenderTransform = Transform.Identity;
        _activeScene = next;
        _transitioning = false;
    }
}