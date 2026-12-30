Imports DevExpress.Xpf.Bars
Imports System.Windows
Imports DevExpress.Xpf.Scheduling

Namespace DXScheduler_PopUpMenuCustomization

    Public Partial Class MainWindow
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub scheduler_PopupMenuShowing(ByVal sender As Object, ByVal e As PopupMenuShowingEventArgs)
            ' Synchronize the check item with the selected appointment before the menu is displayed.
            If e.MenuType = ContextMenuType.AppointmentContextMenu AndAlso Me.scheduler.SelectedAppointments.Count > 0 Then Me.allDayCheck.IsChecked = Me.scheduler.SelectedAppointments(0).AllDay
        End Sub

        Private Sub allDayCheck_CheckedChanged(ByVal sender As Object, ByVal e As ItemClickEventArgs)
            Dim selectedItem As AppointmentItem = Me.scheduler.SelectedAppointments(0)
            selectedItem.AllDay = If(Me.allDayCheck.IsChecked = True, True, False)
        End Sub
    End Class
End Namespace
