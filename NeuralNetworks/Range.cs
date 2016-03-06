using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NeuralNetworks {

	//public interface IRange<T> {
	//	T Min { get; set; }
	//	T Max { get; set; }
	//}


	//public class Range<T> : Range<T, T> where T : IComparable<T> {
	//	public Range(T min, T max) : base(min, max) {
	//	}
	//}

	//public class Range<T, S> : IRange<T> where T : IComparable<T> {

	//	public T Min { get; set; }
	//	public T Max { get; set; }

	//	public Range(T min, T max) {
	//		this.Min = min;
	//		this.Max = max;
	//	}

	//	public bool Includes(T value) =>
	//		value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;

	//	public bool Covers(IRange<T> range) =>
	//		Includes(range.Min) && Includes(range.Max);

	//	public bool CoversMin(IRange<T> range) =>
	//		Includes(range.Min);

	//	public bool CoversMax(IRange<T> range) =>
	//		Includes(range.Max);

	//	public bool Overlaps(IRange<T> range) =>
	//		Includes(range.Min) || Includes(range.Max);

	//	public IEnumerable<T> CreateSequence(Func<T, T> incrementor) {
	//		var rtn = Min;
	//		while (rtn.CompareTo(Max) <= 0) {
	//			yield return rtn;
	//			rtn = incrementor(rtn);
	//		}
	//	}
	//}
}