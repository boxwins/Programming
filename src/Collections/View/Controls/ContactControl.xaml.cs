using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace View.Controls;
/// <summary>
/// Interaction logic for ContactControl.xaml
/// </summary>
public partial class ContactControl : UserControl
{
    private static readonly Regex _allowedPhoneRegex = new Regex(@"^[0-9+\-()\s]+$");

    public ContactControl()
    {
        InitializeComponent();
    }

    private void PhoneNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !_allowedPhoneRegex.IsMatch(e.Text);
    }

    private void PhoneNumber_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetDataPresent(typeof(string)))
        {
            string text = (string)e.DataObject.GetData(typeof(string));
            if (!_allowedPhoneRegex.IsMatch(text))
            {
                e.CancelCommand();
            }
        }
        else
        {
            e.CancelCommand();
        }
    }
}
