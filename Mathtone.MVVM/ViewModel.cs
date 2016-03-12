using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Mathtone.MVVM {

	public class ViewModel : BindableBase {

	}

	public class ViewModel<T> : ViewModel {
		T item;

		public T Item {
			get { return item; }
			set { SetProperty(ref item, value); }
		}

		public ViewModel() {

		}

		public ViewModel(T item) {
			this.Item = item;
		}

		protected void SetProperty<T>(ref T storage, T value, params string[] propertyNames) {
			storage = value;
			foreach(var name in propertyNames) {
				base.OnPropertyChanged(name);
			}
		}
	}
}