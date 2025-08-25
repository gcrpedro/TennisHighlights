using System;
using System.Windows.Input;

namespace TennisHighlightsGUI
{
	// Token: 0x02000011 RID: 17
	public class Command : ICommand
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000F2 RID: 242 RVA: 0x00004FF4 File Offset: 0x000031F4
		// (remove) Token: 0x060000F3 RID: 243 RVA: 0x0000502C File Offset: 0x0000322C
		public event EventHandler CanExecuteChanged;

		// Token: 0x060000F4 RID: 244 RVA: 0x00005061 File Offset: 0x00003261
		public Command(Action<object> execute, Func<object, bool> canExecute = null)
		{
			this._execute = execute;
			this._canExecute = canExecute;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00005077 File Offset: 0x00003277
		public bool CanExecute(object parameter)
		{
			Func<object, bool> canExecute = this._canExecute;
			return canExecute == null || canExecute(parameter);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000508B File Offset: 0x0000328B
		public void Execute(object parameter)
		{
			this._execute(parameter);
		}

		// Token: 0x04000073 RID: 115
		private readonly Action<object> _execute;

		// Token: 0x04000074 RID: 116
		private readonly Func<object, bool> _canExecute;
	}
}
