using MauiApp2.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace MauiApp2.ViewModels
{
    internal class UserPageViewModel : MauiApp2.Model.ObservableObject
    {
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _nickName = string.Empty;
        private string _password = string.Empty;
        private string _email = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isErrorVisible;
        private DateTime _birthDate = DateTime.Today;
        private string _profileImageSource = "dotnet_bot.png"; // תמונת ברירת מחדל

        private bool _isPasswordHidden = true; // ברירת מחדל: מוסתר
        private string _passwordErrorMessage = string.Empty;
        public string ProfileImageSource
        {
            get => _profileImageSource;
            set { _profileImageSource = value; OnPropertyChanged(); }
        }

        public User User { get; set; } = new User();

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); }
        }
        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }
        public string NickName
        {
            get => _nickName;
            set { _nickName = value; OnPropertyChanged(); }
        }
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                ValidatePassword(); // בדיקת תקינות בכל הקלדה
            }
        }

        public bool IsPasswordHidden
        {
            get => _isPasswordHidden;
            set { _isPasswordHidden = value; OnPropertyChanged(); }
        }

        public string PasswordErrorMessage
        {
            get => _passwordErrorMessage;
            set { _passwordErrorMessage = value; OnPropertyChanged(); }
        }
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public DateTime BirthDate
        {
            get => _birthDate;
            set
            {
                if (_birthDate != value)
                {
                    _birthDate = value;
                    OnPropertyChanged();
                    // כאן הקסם קורה: אנחנו מודיעים למערכת שהגיל השתנה כתוצאה משינוי התאריך
                    OnPropertyChanged(nameof(Age));
                }
            }
        }

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public bool IsErrorVisible
        {
            get => _isErrorVisible;
            set { _isErrorVisible = value; OnPropertyChanged(); }
        }

        // הגדרת פקודה (Command) לכפתור
        public ICommand TogglePasswordCommand { get; }
        public ICommand PickImageCommand { get; }

        public ICommand RegisterCommand { get; private set; }

        public UserPageViewModel()
        {
            RegisterCommand = new Command(async () => await OnRegister());
            PickImageCommand = new Command(async () => await OnPickImage());
            TogglePasswordCommand = new Command(() => IsPasswordHidden = !IsPasswordHidden);
        }

        private async System.Threading.Tasks.Task OnRegister()
        {
            IsErrorVisible = false;

            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(NickName))
            {
                ErrorMessage = "נא למלא שדות חובה";
                IsErrorVisible = true;
                return;
            }

            // Use async API
            if (App.Current?.MainPage != null)
                await App.Current.MainPage.DisplayAlertAsync("הצלחה", $"נרשמת בהצלחה, גיל: {Age}", "סגור");
        }
        private async System.Threading.Tasks.Task OnPickImage()
        {
            try
            {
                // פתיחת גלריית התמונות של המכשיר - use PickPhotosAsync (supports multiple)
                var photos = await MediaPicker.Default.PickPhotosAsync();
                var photo = photos?.Count > 0 ? photos[0] : null;

                if (photo != null)
                {
                    // שמירת הנתיב המקומי של התמונה שנבחרה
                    ProfileImageSource = photo.FullPath;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "שגיאה בבחירת תמונה: " + ex.Message;
                IsErrorVisible = true;
            }
        }
        private void ValidatePassword()
        {
            // Regex: לפחות אות אחת באנגלית ומספר אחד, מינימום 6 תווים
            var regex = new System.Text.RegularExpressions.Regex(@"^(?=.*[A-Za-z])(?=.*\d).{6,}$");

            if (string.IsNullOrEmpty(Password))
            {
                PasswordErrorMessage = "חובה להזין סיסמה";
            }
            else if (!regex.IsMatch(Password))
            {
                PasswordErrorMessage = "הסיסמה חייבת לכלול אותיות באנגלית ומספרים (לפחות 6 תווים)";
            }
            else
            {
                PasswordErrorMessage = string.Empty;
            }
        }
    }
}
