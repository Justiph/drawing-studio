using System;
using Microsoft.UI.Xaml.Controls;

namespace DrawingStudio.Services.Navigation
{
    public interface INavigationService
    {
        bool CanGoBack { get; }
        void Initialize(Frame frame);
        void Navigate(Type pageType);
        void GoBack();
    }
}
