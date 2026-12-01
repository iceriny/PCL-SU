using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.VisualTree;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PCL.Core.Test.Network;
using PCL.Navigation;
using PCL.UI.Controls;
using PCL.Views.Shell;

namespace PCL.Core.Test.Navigation;

[TestClass]
[DoNotParallelize]
public sealed class TitleBarNavigationTest
{
    [TestMethod]
    public async Task InstanceTabsReturnHomeInOneClickAndSaveDetailsGoBack()
    {
        DownloadTestEnvironment.EnsureInitialized();
        await using var session = HeadlessUnitTestSession.StartNew(typeof(Application), AvaloniaTestIsolationLevel.PerTest);
        await session.Dispatch(() =>
        {
            var titleBar = new TitleBar();
            var window = new Window { Content = titleBar };
            var innerTitle = titleBar.FindControl<Grid>("PanInnerTitle")!;
            MainTab? selectedTab = null;
            var backRequests = 0;
            titleBar.TabSelected += tab => selectedTab = tab;
            titleBar.BackRequested += () => backRequests++;

            void Show(PageId page, SubPageId subPage) =>
                titleBar.UpdateState(new(new PageRoute(page, subPage), "", true, MainTab.Launch, true, 210d));

            void ClickNavigationButton() => innerTitle.GetVisualDescendants()
                .OfType<MyIconButton>().Single(button => button.IsVisible).PerformClick();

            window.Show();
            try
            {
                Show(PageIds.InstanceSetup, SubPageIds.VersionOverall);
                Show(PageIds.InstanceSetup, SubPageIds.VersionWorld);
                Show(PageIds.VersionSaves, SubPageIds.VersionSavesInfo);
                ClickNavigationButton();
                Assert.AreEqual(1, backRequests);
                Assert.IsNull(selectedTab);

                Show(PageIds.InstanceSetup, SubPageIds.VersionWorld);
                Show(PageIds.InstanceSetup, SubPageIds.VersionScreenshot);
                ClickNavigationButton();
                Assert.AreEqual(MainTab.Launch, selectedTab);
                Assert.AreEqual(1, backRequests);
            }
            finally
            {
                window.Close();
            }
        }, CancellationToken.None);
    }
}
