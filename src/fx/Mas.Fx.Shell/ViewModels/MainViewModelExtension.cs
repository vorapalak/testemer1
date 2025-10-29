using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using System;

namespace Mas.Fx.Shell.ViewModels
{
    public partial class MainViewModel : ObservableObject, IRecipient<NotificationMessage>
    {
        // Handle the NotificationMessage
        public void Receive(NotificationMessage message)
        {
            if (message?.Value.EventName == "Operator Login" && message.Value.IsPrevClick == false)
            {
                OnNextAsync();
                FooterVisibility = Visibility.Visible;
            }
        }

        public void Receive(NextPrevExecuteMessage message)
        {
            if (message != null)
            {
                NextButtonEnable = message.Value;
            }
        }

        private void LoadStaticImages()
        {
            var localSettingsService = ServiceLocator.Get<ILocalSettingsService>();
            string ImagesBasePath = localSettingsService.GetSetting("ImagesBasePath");
            Uri MasIcon = new Uri($"{ImagesBasePath}MASIcon.png");
            LogoImage = _imageLoader.Load(MasIcon);

            Uri Emerson_Logo = new Uri($"{ImagesBasePath}Emerson_Logo.png");
            EmersonLogo = _imageLoader.Load(Emerson_Logo);
        }

        private void ShowRandomImage()
        {
            var localSettingsService = ServiceLocator.Get<ILocalSettingsService>();
            string BackgroundImagesPath = localSettingsService.GetSetting("BackgroundImagesPath");

            if (_activePlugin.CurrentPageModel.GetType() == typeof(OperatorLoginModel))
            {
                int randomNumber = GenerateUsingGuid();
                string[] imagePaths = {
                    $"{BackgroundImagesPath}/BGImg_00.jpg",
                    $"{BackgroundImagesPath}/BGImg_01.jpg",
                    $"{BackgroundImagesPath}/BGImg_02.jpg",
                    $"{BackgroundImagesPath}/BGImg_03.jpg",
                    $"{BackgroundImagesPath}/BGImg_04.jpg",
                    $"{BackgroundImagesPath}/BGImg_05.jpg",
                    $"{BackgroundImagesPath}/BGImg_06.jpg",
                    $"{BackgroundImagesPath}/BGImg_07.jpg",
                    $"{BackgroundImagesPath}/BGImg_08.jpg",
                    $"{BackgroundImagesPath}/BGImg_09.png",
                    $"{BackgroundImagesPath}/BGImg_10.jpg",
                };

                Uri uri = new Uri(imagePaths[randomNumber - 1]);
                BackgroundImage = _imageLoader.Load(uri);
            }
            else
            {
                BackgroundImage = new BitmapImage();
            }
        }

        private static int GenerateUsingGuid()
        {
            int randomNumber = Math.Abs(Guid.NewGuid().GetHashCode() % 11);
            return randomNumber + 1;
        }
    }
}
