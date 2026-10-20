using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace PathoSoft
{
    /// <summary>
    /// Class xử lý tăng/giảm phần số liên tiếp ở cuối số tiêu bản.
    /// Hỗ trợ cả định dạng cũ có dấu '-' (B25-00001) và định dạng mới
    /// không có dấu '-' (26C00001, PK2600001, 26000001...).
    /// Không gọi UI bên ngoài, không gọi btngo_Click.
    /// Chỉ xử lý dữ liệu TextEdit và Button nếu có truyền vào.
    /// </summary>
    public class SequenceManager
    {
        private readonly TextEdit _textEdit;
        private readonly SimpleButton _previousButton;
        private readonly bool _allowExpand;
        private readonly long _minValue;

        public SequenceManager(TextEdit textEdit, SimpleButton previousButton = null,
                               bool allowExpand = true, long minValue = 1)
        {
            _textEdit = textEdit ?? throw new ArgumentNullException(nameof(textEdit));
            _previousButton = previousButton;
            _allowExpand = allowExpand;
            _minValue = minValue;
        }

        public void Next() => Change(1);
        public void Previous() => Change(-1);

        /// <summary>
        /// Thay đổi phần số theo delta. Không gọi hàm bên ngoài.
        /// </summary>
        public void Change(int delta)
        {
            try
            {
                string text = _textEdit.EditValue?.ToString()?.Trim();
                if (string.IsNullOrWhiteSpace(text))
                    return;

                int numberStart = text.Length;
                while (numberStart > 0 && char.IsDigit(text[numberStart - 1]))
                    numberStart--;

                if (numberStart == text.Length)
                {
                    XtraMessageBox.Show("Số tiêu bản phải kết thúc bằng phần số.",
                                        "Lỗi", System.Windows.Forms.MessageBoxButtons.OK);
                    return;
                }

                string prefix = text.Substring(0, numberStart);
                string numberPart = text.Substring(numberStart);

                int originalLen = numberPart.Length;

                if (!long.TryParse(numberPart, out long currentNumber))
                {
                    XtraMessageBox.Show("Phần số thứ tự cuối số tiêu bản không hợp lệ.",
                                        "Lỗi", System.Windows.Forms.MessageBoxButtons.OK);
                    return;
                }

                long newNumber = currentNumber + delta;
                if (newNumber < _minValue)
                {
                    UpdatePreviousButtonState(currentNumber);
                    return;
                }

                string newNumberStr = newNumber.ToString();

                if (newNumberStr.Length <= originalLen)
                    newNumberStr = newNumberStr.PadLeft(originalLen, '0');
                else if (!_allowExpand)
                    return;

                _textEdit.EditValue = prefix + newNumberStr;

                UpdatePreviousButtonState(newNumber);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Lỗi xử lý số thứ tự: " + ex.Message,
                                    "Lỗi", System.Windows.Forms.MessageBoxButtons.OK);
            }
        }

        private void UpdatePreviousButtonState(long number)
        {
            if (_previousButton == null)
                return;

            try
            {
                _previousButton.Enabled = number > _minValue;
            }
            catch
            {
                // bỏ qua lỗi UI
            }
        }
    }
}
