using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Microsoft.Win32;
using System.IO;

namespace Lab3Animation
{
    public partial class MainWindow : Window
    {
        private Random _random = new Random();
        private string _currentFilePath = string.Empty;

        public MainWindow()
        {
            InitializeComponent();
            InitializeAnimations();
        }

        private void InitializeAnimations()
        {
            RunawayButton.MouseEnter += RunawayButton_MouseEnter;
            StartPulsation();
        }

        private void RunawayButton_MouseEnter(object sender, MouseEventArgs e)
        {
            double currentLeft = Canvas.GetLeft(RunawayButton);
            double currentTop = Canvas.GetTop(RunawayButton);

            double newLeft = currentLeft + (_random.NextDouble() * 100 - 50);
            double newTop = currentTop + (_random.NextDouble() * 100 - 50);

            newLeft = Math.Max(0, Math.Min(RunawayCanvas.ActualWidth - RunawayButton.ActualWidth, newLeft));
            newTop = Math.Max(0, Math.Min(RunawayCanvas.ActualHeight - RunawayButton.ActualHeight, newTop));

            DoubleAnimation leftAnimation = new DoubleAnimation();
            leftAnimation.To = newLeft;
            leftAnimation.Duration = TimeSpan.FromSeconds(0.3);
            leftAnimation.EasingFunction = new QuadraticEase() { EasingMode = EasingMode.EaseOut };

            DoubleAnimation topAnimation = new DoubleAnimation();
            topAnimation.To = newTop;
            topAnimation.Duration = TimeSpan.FromSeconds(0.3);
            topAnimation.EasingFunction = new QuadraticEase() { EasingMode = EasingMode.EaseOut };

            RunawayButton.BeginAnimation(Canvas.LeftProperty, leftAnimation);
            RunawayButton.BeginAnimation(Canvas.TopProperty, topAnimation);
        }
        private void StartPulsation()
        {
            DoubleAnimation radiusAnimation = new DoubleAnimation();
            radiusAnimation.From = 0.1;    
            radiusAnimation.To = 0.8;      
            radiusAnimation.Duration = TimeSpan.FromSeconds(2);
            radiusAnimation.AutoReverse = true;
            radiusAnimation.RepeatBehavior = RepeatBehavior.Forever;
            radiusAnimation.EasingFunction = new SineEase() { EasingMode = EasingMode.EaseInOut };
            PulseGradient.BeginAnimation(RadialGradientBrush.RadiusXProperty, radiusAnimation);
            PulseGradient.BeginAnimation(RadialGradientBrush.RadiusYProperty, radiusAnimation);

        }
    }
}