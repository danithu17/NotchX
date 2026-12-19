using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Notchify.Core;

namespace Notchify.Views;

/// <summary>An animated Hello followed by four first-run scenes, all rendered inside the notch capsule.</summary>
public partial class FirstRunView : UserControl
{
    private readonly DispatcherTimer _welcomeTimer = new() { Interval = TimeSpan.FromMilliseconds(2600) };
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
        var textWidth = HelloText.ActualWidth;
        var textHeight = HelloText.ActualHeight;
        var reveal = new RectangleGeometry(new Rect(0, 0, 0, textHeight));
        HelloText.Clip = reveal;
        reveal.BeginAnimation(RectangleGeometry.RectProperty, new RectAnimation(
            new Rect(0, 0, 0, textHeight), new Rect(0, 0, textWidth, textHeight), TimeSpan.FromMilliseconds(1750))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        });
        HelloText.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
        });
        var beam1 = new TranslateTransform(-74, 0);
        HelloBeam1.RenderTransform = beam1;
        beam1.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(-74, 74, TimeSpan.FromMilliseconds(2600))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut },
        });
        var beam2 = new TranslateTransform(56, 0);
        HelloBeam2.RenderTransform = beam2;
        beam2.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(56, -56, TimeSpan.FromMilliseconds(2600))
        {
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut },
        });
        _welcomeTimer.Start();
    }

    private void NameInput_TextChanged(object sender, TextChangedEventArgs e) =>
        ContinueName.IsEnabled = !string.IsNullOrWhiteSpace(NameInput.Text);

    private void NameInput_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter || !ContinueName.IsEnabled) return;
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
