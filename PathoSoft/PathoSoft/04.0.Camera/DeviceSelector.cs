using System;
using System.Data;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Runtime.InteropServices;

using DShowNET;
using DShowNET.Device;

namespace PathoSoft
{


/// <summary> Dialog to let user select a capture device if more then one installed. </summary>
public partial class DeviceSelector : System.Windows.Forms.Form
{
	public DeviceSelector( ArrayList devs )
	{
		// Required for Windows Form Designer support
		InitializeComponent();

		DataTable devices = new DataTable("CaptureDevices");
		devices.Columns.Add("DeviceName", typeof(string));
		devices.Columns.Add("Device", typeof(object));
		foreach( DsDevice d in devs )
		{
			devices.Rows.Add(d.Name, d);
		}
		deviceGrid.DataSource = devices;
		if (deviceView.RowCount > 0)
			deviceView.FocusedRowHandle = 0;
	}

	private void deviceGrid_DoubleClick(object sender, System.EventArgs e)
	{
		this.okButton_Click( sender, e );
	}

	private void okButton_Click(object sender, System.EventArgs e)
	{
		DataRow row = deviceView.GetFocusedDataRow();
		if (row == null)
			return;
		SelectedDevice = row["Device"] as DsDevice;
		Close();
	}

	private void cancelButton_Click(object sender, System.EventArgs e)
	{
		Close();
	}

	public DsDevice		SelectedDevice;
}

}
