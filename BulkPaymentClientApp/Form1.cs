
namespace BulkPaymentClientApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            int count = int.Parse(txtNoOfPayments.Text);
            string csvPath = txtCsvPath.Text;

            if (!File.Exists(csvPath))
            {
                MessageBox.Show("CSV file not found");
                return;
            }
            string fileName = Path.GetFileName(csvPath);
            string fileHash = "9e081d13c492c12a69e772436c2de320b42756a44277690a2c730e738277dce5";
            decimal totalAmount = Convert.ToDecimal("100000.50");
            byte[] csvBytes = File.ReadAllBytes(csvPath);
            string base64Csv = Convert.ToBase64String(csvBytes);

            int dataRowCount = 0;

            dataRowCount = GetRowCount(csvBytes, dataRowCount);

            var apiClient = new PaymentApiClient();

            btnStart.Enabled = false;
            DateTime businessDate = new DateTime(2026, 01, 02);
            int sequence = Convert.ToInt32(txtSeqNbr.Text);

            long startValue = GenerateRunningSequenceNbr(sequence);
            for (int i = 1; i <= count; i++)
            {
                string consentId = Guid.NewGuid().ToString("N");

                long currentValue = startValue + i;
                string runningId = currentValue.ToString();

                Log($"[{i}] Creating Consent: {consentId}");

                bool consentOk = await apiClient.CreateConsentAsync(consentId, fileName, fileHash, dataRowCount, totalAmount, runningId);

                if (!consentOk)
                {
                    Log($"[{i}] Consent failed");
                    continue;
                }

                Log($"[{i}] Consent created");

                Log($"[{i}] Uploading Bulk File");

                bool fileOk = await apiClient.UploadBulkFileAsync(consentId, base64Csv, runningId);

                if (!fileOk)
                {
                    Log($"[{i}] File upload failed");
                    continue;
                }

                Log($"[{i}] Bulk payment submitted");
            }

            btnStart.Enabled = true;
            Log("All payments completed.");
        }

        private static int GetRowCount(byte[] csvBytes, int dataRowCount)
        {
            using (var ms = new MemoryStream(csvBytes))
            using (var reader = new StreamReader(ms))
            {
                bool isFirstLine = true;

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();

                    if (isFirstLine)
                    {
                        isFirstLine = false; // skip header
                        continue;
                    }

                    if (!string.IsNullOrWhiteSpace(line))
                        dataRowCount++;
                }
            }

            return dataRowCount;
        }

        private long GenerateRunningSequenceNbr(int sequenceNumber)
        {
            long result = 0;
            // YYMMDD
            string datePart = DateTime.UtcNow.ToString("yyMMdd");

            // 6-digit running sequence
            string sequencePart = sequenceNumber.ToString("D6");
            result = Convert.ToInt64(datePart + sequencePart);
            return result;
        }
        private void Log(string message)
        {
            txtLog.AppendText($"{DateTime.Now:HH:mm:ss} - {message}{Environment.NewLine}");
        }

        private void btnBrowseCsv_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtCsvPath.Text = dialog.FileName;
            }
        }
    }
}
