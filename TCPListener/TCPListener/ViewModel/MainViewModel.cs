using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.IO.Ports;
using System.Net.Sockets;
using System.Text;
using System.Windows.Input;
using TCPListener.Helper;
using TCPListener.Model;

namespace TCPListener.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    { // Settings
        public string TcpHost { get; set; } = "127.0.0.1";
        public int TcpPort { get; set; } = 9000;
        public string SerialPortName { get; set; } = "COM3";
        public int SerialBaudRate { get; set; } = 9600;

        // State
        public ObservableCollection<Model.DataRow> ReceivedRows { get; } = new();
        private CancellationTokenSource _tcpCts;
        private CancellationTokenSource _serialCts;

        private TcpClient _tcpClient;
        
        private SerialPort _serialPort;

        private string _status = "Idle";
        
        public string Status
        {
            get => _status;
            set { _status = value; Notify(nameof(Status)); } 
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        private void Notify(string p) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        public ICommand StartTcpCommand { get; }
        public ICommand StopTcpCommand { get; }
        public ICommand StartSerialCommand { get; }
        public ICommand StopSerialCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand SaveLogCommand { get; }
        public MainViewModel()
        {
            StartTcpCommand = new RelayCommand(async _ => await StartTcp(), _ => _tcpCts == null);
            StopTcpCommand = new RelayCommand(_ => StopTcp(), _ => _tcpCts != null);
            StartSerialCommand = new RelayCommand(_ => StartSerial(), _ => _serialCts == null);
            StopSerialCommand = new RelayCommand(_ => StopSerial(), _ => _serialCts != null);
            ClearCommand = new RelayCommand(_ => ReceivedRows.Clear());
           
        }
        public async Task StartTcp()
        {
            try
            {
                _tcpCts = new CancellationTokenSource();
                Status = "Connecting TCP...";
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(TcpHost, TcpPort);
                Status = "TCP Connected";
               
                _ = Task.Run(() => ReadTcpLoop(_tcpClient, _tcpCts.Token));
                NotifyCommands();
            }
            catch (Exception ex)
            {
                Status = "TCP Error: " + ex.Message;
                
                _tcpCts = null;
                NotifyCommands();
            }
        }

        public void StopTcp()
        {
            try
            {
                Thread.Sleep(1000);
                _tcpCts?.Cancel();
                _tcpClient?.Close();
                _tcpCts = null;
                Status = "TCP Stopped";
                NotifyCommands();
            }
            catch (Exception ex)
            {
                Status = "TCP Stop Error: " + ex.Message;
                
            }
        }

        private async Task ReadTcpLoop(TcpClient client, CancellationToken token)
        {
            try
            {
                using var stream = client.GetStream();
                var buffer = new byte[2048];
                while (!token.IsCancellationRequested)
                {
                    var read = await stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (read == 0) break;
                    var s = Encoding.UTF8.GetString(buffer, 0, read);
                    AddRow("TCP", s);
                    
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
              
                Status = "TCP Read Error: " + ex.Message;
            }
            finally
            {
                _tcpCts = null;
                NotifyCommands();
            }
        }

        // Serial
        public void StartSerial()
        {
            try
            {
                _serialCts = new CancellationTokenSource();
                _serialPort = new SerialPort(SerialPortName, SerialBaudRate)
                {
                    NewLine = "",
                    ReadTimeout = 2000
                };
                _serialPort.DataReceived += SerialPort_DataReceived;
                _serialPort.Open();
                Status = "Serial Connected";
                NotifyCommands();
            }
            catch (Exception ex)
            {
                Status = "Serial Error: " + ex.Message;
              
                _serialCts = null;
                NotifyCommands();
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                var s = _serialPort.ReadLine();
                AddRow("Serial", s);
            }
            catch (TimeoutException) { }
            catch (Exception ex)
            {
                Status = "Serial Read Error: " + ex.Message;
            }
        }

        public void StopSerial()
        {
            try
            {
                _serialCts?.Cancel();
                if (_serialPort != null)
                {
                    _serialPort.DataReceived -= SerialPort_DataReceived;
                    _serialPort.Close();
                    _serialPort.Dispose();
                    _serialPort = null;
                }
                _serialCts = null;
                Status = "Serial Stopped";
                
                NotifyCommands();
            }
            catch (Exception ex)
            {
               

                Status = "Serial Stop Error: " + ex.Message;
            }
        }

        private void AddRow(string source, string msg)
        {
            App.Current.Dispatcher.Invoke(() =>
            {
                ReceivedRows.Insert(0, new Model.DataRow { Timestamp = DateTime.Now, Source = source, Message = msg.Trim() });
                // Trim collection size
                if (ReceivedRows.Count > 1000) ReceivedRows.RemoveAt(ReceivedRows.Count - 1);
            });
        }

        private void NotifyCommands()
        {
            (StartTcpCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (StopTcpCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (StartSerialCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (StopSerialCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

    }
}
