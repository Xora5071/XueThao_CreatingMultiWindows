using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace XueThao_CreatingMultiWindows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool initFinished = false; // This variable is used to track whether the initialization of the main window is finished.

        //Receipt gWawaReceipt = new Receipt();
        string gTextboxData;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void winMain_ContentRendered(object sender, EventArgs e)
        { 
            /*gWawaReceipt.StoreName = "Wawa";
            gWawaReceipt.Items.Add(new Item("Coffee", 2.99m));
            gWawaReceipt.Items.Add(new Item("Sandwich", 5.49m));
            gWawaReceipt.Items.Add(new Item("Chips", 1.49m));*/
        }

        private void btnStepInto_Click(object sender, RoutedEventArgs e)
        {// This method is the event handler for the button click event. When the button is clicked, it will execute the code inside this method.
            Window2 window2 = new Window2();
            MessageBox.Show("About to open Window2"); // This message box will be shown before opening Window2, the user is about to open the second window

            winMain.Visibility = Visibility.Hidden; // Hide the main window before showing the second window

            window2.ShowDialog();

            winMain.Visibility = Visibility.Visible; // Show the main window again after Window2 is closed

            MessageBox.Show("Returned to main after closing window 2"); // This message box will be shown after Window2 is closed, control has returned to the main window
        }

        private void txtTesting_MouseEnter(object sender, MouseEventArgs e)
        {
            gTextboxData = txtTesting.Text; // Store the current text of the textbox in a variable when the mouse enters the textbox
            txtTesting.FontSize = 16;
            //txtTesting.Text = gWawaReceipt.ToString(); // Change the text of the textbox to the string representation of the gWawaReceipt object when the mouse enters the textbox

        }
       
        private void txtTesting_MouseLeave(object sender, MouseEventArgs e)
        {
            if (initFinished)
            {
                txtTesting.FontSize = 10;
                txtTesting.Text = gTextboxData; // Restore the original text of the textbox when the mouse leaves the textbox
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close(); // This method is the event handler for the exit button click event.
        }
    }
}