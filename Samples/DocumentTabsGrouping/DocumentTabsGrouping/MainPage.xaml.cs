using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Syncfusion.UI.Xaml.Docking;

namespace DocumentTabsGrouping
{
    public sealed partial class MainPage : Page
    {
        private int mergedPaneCount;

        // Panes created in code have no generated x:Name fields, so keep references here.
        private DockPane codeBehindPane = null!;
        private DockPane appXamlPane = null!;

        public MainPage()
        {
            InitializeComponent();

            // To build the layout in code-behind instead of XAML: enable the next line,
            // and comment out the DocumentGroups block in MainPage.xaml.
            // CreateDocumentGroupsInCode();
        }

        // Moves the MainWindow.xaml.cs document into a new group below App.xaml.
        private void SplitPane_Click(object sender, RoutedEventArgs e)
        {
            // Layout created in XAML: keep this line enabled.
            dockingManager.SplitDocumentPane(MainWindowCS, AppXaml, Dock.Bottom);

            // Layout created in code-behind: enable this line and comment out the XAML line above.
            // dockingManager.SplitDocumentPane(codeBehindPane, appXamlPane, Dock.Bottom);

            splitButton.IsEnabled = false;
        }

        // Adds a new pane as a tab in the same group as App.xaml.
        private void MergePane_Click(object sender, RoutedEventArgs e)
        {
            mergedPaneCount++;
            var pane = new DockPane()
            {
                Header = $"GitChanges {mergedPaneCount}",
                DockState = DockState.Docked,
                Content = new TextBox()
                {
                    Text = "Git changes...",
                    AcceptsReturn = true
                }
            };
            dockingManager.Panes.Add(pane);

            // Layout created in XAML: keep this line enabled.
            dockingManager.MergeDocumentPane(pane, AppXaml);

            // Layout created in code-behind: enable this line and comment out the XAML line above.
            // dockingManager.MergeDocumentPane(pane, appXamlPane);
        }

        // Code equivalent of the DocumentGroups defined in MainPage.xaml.
        private void CreateDocumentGroupsInCode()
        {
            var leftRightContainer = new DocumentSplitContainer() { Orientation = Orientation.Horizontal };
            var topBottomContainer = new DocumentSplitContainer() { Orientation = Orientation.Vertical };

            var tabGroup1 = new DocumentTabGroup();
            tabGroup1.Items.Add(CreateDocument("MainWindow.xaml", "Main document editor..."));
            codeBehindPane = CreateDocument("MainWindow.xaml.cs", "Main code-behind editor...");
            tabGroup1.Items.Add(codeBehindPane);

            var tabGroup2 = new DocumentTabGroup();
            appXamlPane = CreateDocument("App.xaml", "Application resources...");
            tabGroup2.Items.Add(appXamlPane);

            var tabGroup3 = new DocumentTabGroup();
            tabGroup3.Items.Add(CreateDocument("MainViewModel.cs", "ViewModel logic..."));

            topBottomContainer.Items.Add(tabGroup1);
            topBottomContainer.Items.Add(tabGroup2);
            leftRightContainer.Items.Add(tabGroup3);
            leftRightContainer.Items.Add(topBottomContainer);

            dockingManager.DocumentGroups.Add(leftRightContainer);
        }

        private static DockPane CreateDocument(string header, string text) => new DockPane()
        {
            Header = header,
            DockState = DockState.Document,
            Content = new TextBox() { Text = text, AcceptsReturn = true }
        };
    }
}
