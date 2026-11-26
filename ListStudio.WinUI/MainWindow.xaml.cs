using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.ApplicationModel.DataTransfer;

namespace ListStudio;

public sealed partial class MainWindow : Window
{
    private bool _sortDescending;

    public MainWindow()
    {
        InitializeComponent();
        AppWindow.Resize(new Windows.Graphics.SizeInt32(1420, 900));
        UpdateSummaries();
    }

    private void Sort_Click(object sender, RoutedEventArgs e)
    {
        var direction = _sortDescending ? "descending" : "ascending";
        OutputTextBox.Text = ListOperations.Sort(InputTextBox.Text, _sortDescending);
        _sortDescending = !_sortDescending;
        SortButton.Content = _sortDescending ? "Sort Z-A" : "Sort A-Z";
        SetStatus($"Sorted {direction}.");
        UpdateSummaries();
    }

    private void Sql_Click(object sender, RoutedEventArgs e)
    {
        OutputTextBox.Text = ListOperations.FormatSql(InputTextBox.Text);
        SetStatus("Formatted as SQL values.");
        UpdateSummaries();
    }

    private void Duplicates_Click(object sender, RoutedEventArgs e)
    {
        OutputTextBox.Text = ListOperations.FindDuplicates(InputTextBox.Text);
        SetStatus("Found repeated values.");
        UpdateSummaries();
    }

    private void Uniques_Click(object sender, RoutedEventArgs e)
    {
        OutputTextBox.Text = ListOperations.FindUniqueValues(InputTextBox.Text);
        SetStatus("Found values that occur once.");
        UpdateSummaries();
    }

    private void Count_Click(object sender, RoutedEventArgs e)
    {
        OutputTextBox.Text = ListOperations.Count(InputTextBox.Text).ToString();
        SetStatus("Counted list values.");
        UpdateSummaries();
    }

    private void Search_Click(object sender, RoutedEventArgs e)
    {
        OutputTextBox.Text = ListOperations.Search(InputTextBox.Text, SearchTextBox.Text);
        SetStatus("Search complete.");
        UpdateSummaries();
    }

    private void SearchTextBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
        {
            Search_Click(sender, e);
            e.Handled = true;
        }
    }

    private async void Paste_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var clipboardContent = Clipboard.GetContent();
            if (!clipboardContent.Contains(StandardDataFormats.Text))
            {
                SetStatus("The clipboard does not contain text.");
                return;
            }

            InputTextBox.Text = await clipboardContent.GetTextAsync();
            SetStatus("Pasted text from the clipboard.");
        }
        catch (COMException ex)
        {
            SetStatus($"Could not read the clipboard: {ex.Message}");
        }
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(OutputTextBox.Text))
        {
            SetStatus("There is no result to copy.");
            return;
        }

        try
        {
            var package = new DataPackage();
            package.SetText(OutputTextBox.Text);
            Clipboard.SetContent(package);
            SetStatus("Copied the result to the clipboard.");
        }
        catch (COMException ex)
        {
            SetStatus($"Could not write to the clipboard: {ex.Message}");
        }
    }

    private void InputTextBox_TextChanged(object sender, RoutedEventArgs e)
    {
        UpdateSummaries();
    }

    private void UpdateSummaries()
    {
        InputSummary.Text = $"{ListOperations.Count(InputTextBox?.Text ?? string.Empty)} items";
        OutputSummary.Text = $"{ListOperations.Count(OutputTextBox?.Text ?? string.Empty)} items";
    }

    private void SetStatus(string message)
    {
        StatusTextBlock.Text = message;
    }
}
