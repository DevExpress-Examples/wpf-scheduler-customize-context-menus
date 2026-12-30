using DevExpress.Xpf.Bars;
using System.Windows;
using DevExpress.Xpf.Scheduling;

namespace DXScheduler_PopUpMenuCustomization {
    public partial class MainWindow : Window {
        public MainWindow() {
            InitializeComponent();
        }

        private void scheduler_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e) {
            // Synchronize the check item with the selected appointment before the menu is displayed.
            if (e.MenuType == ContextMenuType.AppointmentContextMenu && scheduler.SelectedAppointments.Count > 0)
                allDayCheck.IsChecked = scheduler.SelectedAppointments[0].AllDay;
        }

        private void allDayCheck_CheckedChanged(object sender, ItemClickEventArgs e) {
            AppointmentItem selectedItem = scheduler.SelectedAppointments[0];
            selectedItem.AllDay = (allDayCheck.IsChecked == true) ? true : false;
        }
    }
}
