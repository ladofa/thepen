using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ThePen
{
	/// <summary>
	/// Interaction logic for SettingOneKey.xaml
	/// </summary>
	public partial class SettingOneKey : UserControl
	{
		public SettingOneKey()
		{
			InitializeComponent();

			//shows "1" instead of "D1", stores the Key itself
			TriggerComboBox.ItemsSource = KeyNames.All;
			TriggerComboBox.DisplayMemberPath = nameof(KeyNames.Item.Name);
			TriggerComboBox.SelectedValuePath = nameof(KeyNames.Item.Key);
		}

		public Key Value
		{
			set
			{
				TriggerComboBox.SelectedValue = value;
			}

			get
			{
				return TriggerComboBox.SelectedValue is Key key ? key : Key.None;
			}
		}
	}
}
