using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;

namespace WpfThemes.Controls.Dialogs
{
	public partial class ProgressDialog : BaseDialog
	{
		public static readonly DependencyProperty ProgressBarForegroundProperty = DependencyProperty.Register("ProgressBarForeground", typeof(Brush), typeof(ProgressDialog), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

		public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(ProgressDialog), new PropertyMetadata((object)null));

		public static readonly DependencyProperty IsCancelableProperty = DependencyProperty.Register("IsCancelable", typeof(bool), typeof(ProgressDialog), new PropertyMetadata(false, delegate(DependencyObject s, DependencyPropertyChangedEventArgs e)
		{
			((ProgressDialog)s).PART_NegativeButton.Visibility = ((!(bool)e.NewValue) ? Visibility.Hidden : Visibility.Visible);
		}));

		public static readonly DependencyProperty NegativeButtonTextProperty = DependencyProperty.Register("NegativeButtonText", typeof(string), typeof(ProgressDialog), new PropertyMetadata("Cancel"));

		public string Message
		{
			get
			{
				return (string)GetValue(MessageProperty);
			}
			set
			{
				SetValue(MessageProperty, value);
			}
		}

		public bool IsCancelable
		{
			get
			{
				return (bool)GetValue(IsCancelableProperty);
			}
			set
			{
				SetValue(IsCancelableProperty, value);
			}
		}

		public string NegativeButtonText
		{
			get
			{
				return (string)GetValue(NegativeButtonTextProperty);
			}
			set
			{
				SetValue(NegativeButtonTextProperty, value);
			}
		}

		public Brush ProgressBarForeground
		{
			get
			{
				return (Brush)GetValue(ProgressBarForegroundProperty);
			}
			set
			{
				SetValue(ProgressBarForegroundProperty, value);
			}
		}

		internal CancellationToken CancellationToken
		{
			get
			{
				return base.DialogSettings.CancellationToken;
			}
		}

		internal double Minimum
		{
			get
			{
				return PART_ProgressBar.Minimum;
			}
			set
			{
				PART_ProgressBar.Minimum = value;
			}
		}

		internal double Maximum
		{
			get
			{
				return PART_ProgressBar.Maximum;
			}
			set
			{
				PART_ProgressBar.Maximum = value;
			}
		}

		internal double ProgressValue
		{
			get
			{
				return PART_ProgressBar.Value;
			}
			set
			{
				PART_ProgressBar.IsIndeterminate = false;
				PART_ProgressBar.Value = value;
			}
		}

		internal ProgressDialog()
			: this(null)
		{
		}

		internal ProgressDialog(ThemedWindow parentWindow)
			: this(parentWindow, null)
		{
		}

		internal ProgressDialog(ThemedWindow parentWindow, MetroDialogSettings settings)
			: base(parentWindow, settings)
		{
			InitializeComponent();
		}

		protected override void OnLoaded()
		{
			NegativeButtonText = base.DialogSettings.NegativeButtonText;
		}

		internal void SetIndeterminate()
		{
			PART_ProgressBar.IsIndeterminate = true;
		}

	}
}
