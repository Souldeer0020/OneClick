using OneClickBusiness.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OneClickPOS.Data
{
    public class GlobalExceptionHandler
    {
        public static void Handle(Exception exception)
        {
            string message;
            string title = "Error";

            if (exception is BadRequestException)
            {
                message = string.IsNullOrWhiteSpace(exception.Message)
                    ? "Bad request"
                    : exception.Message;
            }
            else if (exception is ConflictException)
            {
                message = string.IsNullOrWhiteSpace(exception.Message)
                    ? "Conflict occurred"
                    : exception.Message;
            }
            else if (exception is NotFoundException)
            {
                message = string.IsNullOrWhiteSpace(exception.Message)
                    ? "Resource not found"
                    : exception.Message;
            }
            else if (exception is InternalServerErrorException)
            {
                message = string.IsNullOrWhiteSpace(exception.Message)
                    ? "Internal server error"
                    : exception.Message;
            }
            else
            {
                message = string.IsNullOrWhiteSpace(exception.Message)
                    ? "Unexpected error occurred"
                    : exception.Message;
            }
            DevExpress.XtraEditors.XtraMessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //MessageBox.Show(
            //    message,
            //    title,
            //    MessageBoxButtons.OK,
            //    MessageBoxIcon.Error
            //);
        }
    }
}
