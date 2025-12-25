using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ChatBotLLM.Models;
using ChatBotLLM.Services;

namespace ChatBotLLM
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<ChatMessage> _messages;
        private readonly OpenAIService _openAIService;
        private bool _isLoading;

        public MainWindow()
        {
            InitializeComponent();
            _messages = new ObservableCollection<ChatMessage>();
            ChatItemsControl.ItemsSource = _messages;
            _openAIService = new OpenAIService();
            
            // API key kontrolü
            if (string.IsNullOrEmpty(_openAIService.ApiKey))
            {
                ShowStatus("Uyarı: OpenAI API anahtarı bulunamadı. Lütfen appsettings.json dosyasına API anahtarınızı ekleyin.", isError: true);
            }
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendMessage();
        }

        private async void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !Keyboard.IsKeyDown(Key.LeftShift) && !Keyboard.IsKeyDown(Key.RightShift))
            {
                e.Handled = true;
                await SendMessage();
            }
        }

        private void MessageTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            SendButton.IsEnabled = !string.IsNullOrWhiteSpace(MessageTextBox.Text) && !_isLoading;
        }

        private async System.Threading.Tasks.Task SendMessage()
        {
            var userMessage = MessageTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(userMessage) || _isLoading)
                return;

            // Kullanıcı mesajını ekle
            AddMessage("Kullanıcı", userMessage, true);
            MessageTextBox.Clear();
            MessageTextBox.Focus();

            // Bot yanıtını bekle
            SetLoadingState(true);
            HideStatus();

            try
            {
                var botResponse = await _openAIService.GetChatResponseAsync(userMessage);
                AddMessage("Bot", botResponse, false);
            }
            catch (Exception ex)
            {
                ShowStatus($"Hata: {ex.Message}", isError: true);
                AddMessage("Bot", "Üzgünüm, bir hata oluştu. Lütfen tekrar deneyin.", false);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void AddMessage(string sender, string content, bool isUser)
        {
            var message = new ChatMessage
            {
                Sender = sender,
                Content = content,
                BackgroundColor = isUser ? new SolidColorBrush(Color.FromRgb(74, 144, 226)) : new SolidColorBrush(Color.FromRgb(232, 236, 239)),
                ForegroundColor = isUser ? Brushes.White : new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Alignment = isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left
            };

            _messages.Add(message);
            
            // Scroll to bottom
            Dispatcher.BeginInvoke(new Action(() =>
            {
                ChatScrollViewer.ScrollToEnd();
            }), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            _messages.Clear();
            HideStatus();
            MessageTextBox.Focus();
        }

        private void SetLoadingState(bool isLoading)
        {
            _isLoading = isLoading;
            SendButton.IsEnabled = !isLoading && !string.IsNullOrWhiteSpace(MessageTextBox.Text);
            MessageTextBox.IsEnabled = !isLoading;
            
            if (isLoading)
            {
                ShowStatus("Yanıt bekleniyor...", isError: false);
            }
            else
            {
                HideStatus();
            }
        }

        private void ShowStatus(string message, bool isError)
        {
            StatusTextBlock.Text = message;
            StatusBorder.Background = isError 
                ? new SolidColorBrush(Color.FromRgb(248, 215, 218)) 
                : new SolidColorBrush(Color.FromRgb(212, 237, 218));
            StatusTextBlock.Foreground = isError 
                ? new SolidColorBrush(Color.FromRgb(114, 28, 36)) 
                : new SolidColorBrush(Color.FromRgb(15, 81, 50));
            StatusBorder.Visibility = Visibility.Visible;
        }

        private void HideStatus()
        {
            StatusBorder.Visibility = Visibility.Collapsed;
        }
    }
}

