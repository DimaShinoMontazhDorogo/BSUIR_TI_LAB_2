using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace LFSR_Cipher
{
    public partial class Form1 : Form
    {
        // Параметры LFSR
        private const int REGISTER_SIZE = 24;
        private int[] feedbackPositions = new int[] { 24, 4, 3, 1 };

        // Данные
        private string currentFilePath = "";
        private byte[] originalData;
        private byte[] encryptedData;
        private byte[] keyStreamBytes; // Ключевой поток в виде байтов
        private string keyStreamBits;

        public Form1()
        {
            InitializeComponent();
        }

        // Обработчик для ввода только 0 и 1
        private void txtInitialState_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(e.KeyChar == '0' || e.KeyChar == '1' || e.KeyChar == (char)Keys.Back))
            {
                e.Handled = true;
            }
        }

        // Проверка количества введенных бит
        private void txtInitialState_TextChanged(object sender, EventArgs e)
        {
            bool isValid = txtInitialState.Text.Length == REGISTER_SIZE && IsValidBinary(txtInitialState.Text);
            btnEncrypt.Enabled = isValid;
            btnDecrypt.Enabled = isValid;

            if (isValid)
            {
                lblStatus.Text = "Готов к шифрованию/дешифрованию";
                lblStatus.ForeColor = Color.Green;
            }
            else if (txtInitialState.Text.Length > 0)
            {
                lblStatus.Text = $"Необходимо ввести {REGISTER_SIZE} бит (сейчас: {txtInitialState.Text.Length})";
                lblStatus.ForeColor = Color.Red;
            }
            else
            {
                lblStatus.Text = "Готов";
                lblStatus.ForeColor = Color.Green;
            }
        }

        private bool IsValidBinary(string text)
        {
            foreach (char c in text)
            {
                if (c != '0' && c != '1')
                    return false;
            }
            return true;
        }

        // Выбор файла
        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = openFileDialog.FileName;
                try
                {
                    originalData = File.ReadAllBytes(currentFilePath);
                    long fileSizeKB = originalData.Length / 1024;
                    string sizeStr = fileSizeKB > 0 ? $"{fileSizeKB} KB" : $"{originalData.Length} байт";

                    lblFileName.Text = $"Файл: {Path.GetFileName(currentFilePath)}";
                    lblFileSize.Text = $"Размер: {sizeStr}";
                    lblStatus.Text = $"Файл загружен: {Path.GetFileName(currentFilePath)}";
                    lblStatus.ForeColor = Color.Green;

                    ShowOriginalBinary();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки файла: {ex.Message}");
                }
            }
        }

        // Функция для форматированного вывода бинарных данных (как в Go)
        private string FormatBinaryData(byte[] data)
        {
            if (data == null || data.Length == 0)
                return "";

            StringBuilder result = new StringBuilder();

            if (data.Length > 20)
            {
                // Первые 10 байт
                for (int i = 0; i < 10; i++)
                {
                    result.Append(Convert.ToString(data[i], 2).PadLeft(8, '0'));
                    result.Append(" ");
                }

                result.Append("........... ");

                // Последние 10 байт
                for (int i = data.Length - 10; i < data.Length; i++)
                {
                    result.Append(Convert.ToString(data[i], 2).PadLeft(8, '0'));
                    if (i < data.Length - 1)
                        result.Append(" ");
                }
            }
            else
            {
                // Все байты, если их меньше или равно 20
                for (int i = 0; i < data.Length; i++)
                {
                    result.Append(Convert.ToString(data[i], 2).PadLeft(8, '0'));
                    if (i < data.Length - 1)
                        result.Append(" ");
                }
            }

            return result.ToString().Trim();
        }

        // Форматирование ключевого потока (первые 10 байт и последние 10 байт)
        private string FormatKeyStream(byte[] keyBytes)
        {
            if (keyBytes == null || keyBytes.Length == 0)
                return "";

            StringBuilder result = new StringBuilder();

            if (keyBytes.Length > 20)
            {
                // Первые 10 байт
                for (int i = 0; i < 10; i++)
                {
                    result.Append(Convert.ToString(keyBytes[i], 2).PadLeft(8, '0'));
                    result.Append(" ");
                }

                result.Append("........... ");

                // Последние 10 байт
                for (int i = keyBytes.Length - 10; i < keyBytes.Length; i++)
                {
                    result.Append(Convert.ToString(keyBytes[i], 2).PadLeft(8, '0'));
                    if (i < keyBytes.Length - 1)
                        result.Append(" ");
                }
            }
            else
            {
                // Все байты, если их меньше или равно 20
                for (int i = 0; i < keyBytes.Length; i++)
                {
                    result.Append(Convert.ToString(keyBytes[i], 2).PadLeft(8, '0'));
                    if (i < keyBytes.Length - 1)
                        result.Append(" ");
                }
            }

            return result.ToString().Trim();
        }

        private void ShowOriginalBinary()
        {
            if (originalData != null && originalData.Length > 0)
            {
                txtOriginalBinary.Text = FormatBinaryData(originalData);
            }
        }

        private void ShowEncryptedBinary()
        {
            if (encryptedData != null && encryptedData.Length > 0)
            {
                txtEncryptedBinary.Text = FormatBinaryData(encryptedData);
            }
        }

        private void ShowKeyStream()
        {
            if (keyStreamBytes != null && keyStreamBytes.Length > 0)
            {
                txtKeyStream.Text = FormatKeyStream(keyStreamBytes);
            }
        }

        // Класс LFSR
        private class LFSR
        {
            private int[] register;
            private int[] feedbackBits;
            private int size;

            public LFSR(string initialState, int[] feedbackPositions)
            {
                size = initialState.Length;
                register = new int[size];

                // Инициализация регистра (биты от старшего к младшему)
                for (int i = 0; i < size; i++)
                {
                    register[i] = int.Parse(initialState[i].ToString());
                }

                feedbackBits = new int[feedbackPositions.Length];
                for (int i = 0; i < feedbackPositions.Length; i++)
                {
                    feedbackBits[i] = feedbackPositions[i] - 1;
                }
            }

            public int NextBit()
            {
                // Выходной бит - старший (как при сдвиге влево)
                int outputBit = register[0];

                // Вычисление обратной связи
                int feedback = 0;
                foreach (int pos in feedbackBits)
                {
                    feedback ^= register[pos];
                }

                // Сдвиг влево
                for (int i = 0; i < size - 1; i++)
                {
                    register[i] = register[i + 1];
                }

                // Новый бит в конец
                register[size - 1] = feedback;

                return outputBit;
            }

            public string GenerateBits(int count)
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < count; i++)
                {
                    sb.Append(NextBit());
                }
                return sb.ToString();
            }

            // Генерация ключевого потока в виде байтов
            public byte[] GenerateBytes(int byteCount)
            {
                byte[] result = new byte[byteCount];
                byte currentByte = 0;
                int bitPos = 0;

                for (int i = 0; i < byteCount * 8; i++)
                {
                    int bit = NextBit();
                    currentByte = (byte)((currentByte << 1) | bit);
                    bitPos++;

                    if (bitPos == 8)
                    {
                        result[i / 8] = currentByte;
                        currentByte = 0;
                        bitPos = 0;
                    }
                }

                // Если остались биты, дополняем нулями справа
                if (bitPos > 0)
                {
                    currentByte <<= (8 - bitPos);
                    result[byteCount - 1] = currentByte;
                }

                return result;
            }
        }

        // Шифрование
        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath) || originalData == null)
            {
                MessageBox.Show("Сначала выберите файл!");
                return;
            }

            try
            {
                Application.DoEvents();

                LFSR lfsr = new LFSR(txtInitialState.Text, feedbackPositions);
                int totalBytes = originalData.Length;

                // Генерируем ключевой поток в виде байтов
                keyStreamBytes = lfsr.GenerateBytes(totalBytes);

                // Сохраняем также битовое представление (для обратной совместимости)
                int totalBits = originalData.Length * 8;
                keyStreamBits = lfsr.GenerateBits(totalBits);

                // Показываем ключевой поток
                ShowKeyStream();

                encryptedData = new byte[originalData.Length];
                for (int i = 0; i < originalData.Length; i++)
                {
                    encryptedData[i] = (byte)(originalData[i] ^ keyStreamBytes[i]);
                }

                ShowEncryptedBinary();

                saveFileDialog.FileName = Path.GetFileNameWithoutExtension(currentFilePath) +
                    "_encrypted" + Path.GetExtension(currentFilePath);

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(saveFileDialog.FileName, encryptedData);
                    lblStatus.Text = $"Файл зашифрован: {Path.GetFileName(saveFileDialog.FileName)}";
                    lblStatus.ForeColor = Color.Green;

                    MessageBox.Show("Шифрование завершено!");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // Расшифровка
        private void btnDecrypt_Click(object sender, EventArgs e)
        {
            if (encryptedData == null)
            {
                MessageBox.Show("Сначала зашифруйте файл!");
                return;
            }

            try
            {
                Application.DoEvents();

                byte[] decryptedData = new byte[encryptedData.Length];
                for (int i = 0; i < encryptedData.Length; i++)
                {
                    decryptedData[i] = (byte)(encryptedData[i] ^ keyStreamBytes[i]);
                }

                saveFileDialog.FileName = Path.GetFileNameWithoutExtension(currentFilePath) +
                    "_decrypted" + Path.GetExtension(currentFilePath);

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllBytes(saveFileDialog.FileName, decryptedData);

                    bool match = true;
                    if (decryptedData.Length == originalData.Length)
                    {
                        for (int i = 0; i < decryptedData.Length; i++)
                        {
                            if (decryptedData[i] != originalData[i])
                            {
                                match = false;
                                break;
                            }
                        }
                    }
                    else
                    {
                        match = false;
                    }

                    if (match)
                    {
                        lblStatus.Text = $"Файл расшифрован: {Path.GetFileName(saveFileDialog.FileName)}";
                        lblStatus.ForeColor = Color.Green;
                        MessageBox.Show("Расшифровка успешна! Файл восстановлен.");
                    }
                    else
                    {
                        lblStatus.Text = "Расшифровка завершена, но файл не совпадает с исходным";
                        lblStatus.ForeColor = Color.Orange;
                        MessageBox.Show("Внимание! Файл не совпадает с исходным.");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}