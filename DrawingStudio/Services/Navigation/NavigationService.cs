using System;
using Microsoft.UI.Xaml.Controls;

namespace DrawingStudio.Services.Navigation
{
    public class NavigationService : INavigationService
    {
        private Frame? _frame;

        public bool CanGoBack => _frame?.CanGoBack ?? false;

        public void Initialize(Frame frame)
        {
            _frame = frame;
        }

        public void Navigate(Type pageType)
        {
            if (_frame == null)
                throw new InvalidOperationException("NavigationService is not initialized with a Frame.");

            _frame.Navigate(pageType);
        }

        public void GoBack()
        {
            if (CanGoBack)
            {
                _frame!.GoBack();
            }
        }
    }
}
