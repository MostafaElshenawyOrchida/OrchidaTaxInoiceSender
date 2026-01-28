using OrchidaTaxInoiceSender.Infrastructure;
using OrchidaTaxInoiceSender.Interfaces;
using OrchidaTaxInoiceSender.Services;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Input;

namespace OrchidaTaxInoiceSender.ViewModel
{
    public class InvoiceViewModel : BaseViewModel
    {
        private string _jsonContent;
        public string JsonContent
        {
            get => _jsonContent;
            set
            {
                _jsonContent = value;
                OnPropertyChanged();
            }
        }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }

        private readonly IInvoiceApiClient _api;
        private readonly OfflineQueueService _queue;

        public ICommand SendCommand { get; }

        public InvoiceViewModel()
        {
            _api = new InvoiceApiClient(new HttpClient());
            _queue = new OfflineQueueService();

            SendCommand = new RelayCommand(async _ => await SendAsync());
        }

        private async Task SendAsync()
        {
            if (string.IsNullOrWhiteSpace(JsonContent))
            {
                StatusMessage = "JSON cannot be empty!";
                return;
            }

            try
            {
                string apiResponse = await _api.SendInvoiceAsync(JsonContent);
                StatusMessage = $"API Response:\n{apiResponse}";
            }
            catch (Exception ex)
            {
                _queue.Enqueue(JsonContent);
                StatusMessage = $"Offline – invoice queued!\nError: {ex.Message}";
            }
        }
    }
}
