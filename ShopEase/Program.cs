using System;
using System.Windows.Forms;
using ShopEase.Forms;

namespace ShopEase
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new OwnerPickerForm());   // start form: choose which shop owner to work as
        }
    }
}
