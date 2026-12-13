using NStar.MathLib;

namespace RedStarMath.Tests;

[TestClass]
public class DeccomplexTests
{
	private static readonly int MantissaLength = 300;

	[TestMethod]
	public void ComplexTest()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		var counter = 0;
		List<byte> bytes = new(1024);
	l1:
		var m = ConstructDecimal(bytes, random);
		var m2 = ConstructDecimal(bytes, random);
		Deccomplex mc = new(m, m2);
		LongDeccomplex lmc = new(mc, MantissaLength);
		Validate();
		var actions = new[]
		{
			() =>
			{
				var op = (byte)random.Next(256);
				if ((double)mc.Real + op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = (byte)random.Next(256);
				if ((double)mc.Real - op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = (byte)random.Next(256);
				if ((double)mc.Real * op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary * op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = (byte)random.Next(256);
				if (op == 0)
					return;
				if ((double)mc.Real / op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary / op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				var op = random.Next();
				if ((double)mc.Real + op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = random.Next();
				if ((double)mc.Real - op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = random.Next();
				if ((double)mc.Real * op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary * op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = random.Next();
				if (op == 0)
					return;
				if ((double)mc.Real / op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary / op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				var op = (uint)random.Next() + (random.Next(2) == 0 ? 0 : 1u << 31);
				if ((double)mc.Real + op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = (uint)random.Next() + (random.Next(2) == 0 ? 0 : 1u << 31);
				if ((double)mc.Real - op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = (uint)random.Next() + (random.Next(2) == 0 ? 0 : 1u << 31);
				if ((double)mc.Real * op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary * op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = (uint)random.Next() + (random.Next(2) == 0 ? 0 : 1u << 31);
				if (op == 0)
					return;
				if ((double)mc.Real / op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary / op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				var op = random.NextInt64();
				if ((double)mc.Real + op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc += op;
				lmc += (decimal)op;
				Validate();
			}, () =>
			{
				var op = random.NextInt64();
				if ((double)mc.Real - op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc -= op;
				lmc -= (decimal)op;
				Validate();
			}, () =>
			{
				var op = random.NextInt64();
				if ((double)mc.Real * op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary * op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc *= op;
				lmc *= (decimal)op;
				Validate();
			}, () =>
			{
				var op = random.NextInt64();
				if (op == 0)
					return;
				if ((double)mc.Real / op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary / op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc /= op;
				lmc /= (decimal)op;
				Validate();
			}, () =>
			{
				var op = (ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63);
				if ((double)mc.Real + op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc += op;
				lmc += (decimal)op;
				Validate();
			}, () =>
			{
				var op = (ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63);
				if ((double)mc.Real - op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc -= op;
				lmc -= (decimal)op;
				Validate();
			}, () =>
			{
				var op = (ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63);
				if ((double)mc.Real * op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary * op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc *= op;
				lmc *= (decimal)op;
				Validate();
			}, () =>
			{
				var op = (ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63);
				if (op == 0)
					return;
				if ((double)mc.Real / op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary / op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc /= op;
				lmc /= (decimal)op;
				Validate();
			}, () =>
			{
				var op = ConstructDecimal(bytes, random);
				if ((double)mc.Real + (double)op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = ConstructDecimal(bytes, random);
				if ((double)mc.Real - (double)op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = ConstructDecimal(bytes, random);
				if ((double)mc.Real * (double)op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary * (double)op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = ConstructDecimal(bytes, random);
				if (op.Equals(0))
					return;
				if ((double)mc.Real / (double)op is < (double)decimal.MinValue or > (double)decimal.MaxValue
					|| (double)mc.Imaginary / (double)op is < (double)decimal.MinValue or > (double)decimal.MaxValue)
					return;
				mc /= op;
				lmc /= op;
				Validate();
			},
		};
		for (var i = 0; i < 1000; i++)
		{
			if (random.Next(100) == 0)
				mc = ConstructDecimal(bytes, random);
			lmc = new(mc, MantissaLength);
			actions.Random(random)();
		}
		if (counter++ < 10000)
			goto l1;
		void Validate() => Assert.AreEqual(mc, (Deccomplex)lmc);
	}

	private static decimal ConstructDecimal(List<byte> bytes, Random random)
	{
		bytes.FillInPlace(random.Next(17), _ => (byte)random.Next(256));
		if (random.Next(2) == 0)
			bytes.Resize(16);
		else
			bytes.ResizeLeft(16);
		var i1 = BitConverter.ToInt32(bytes.AsSpan());
		var i2 = BitConverter.ToInt32(bytes.AsSpan(4));
		var i3 = BitConverter.ToInt32(bytes.AsSpan(8));
		var i4 = BitConverter.ToInt32(bytes.AsSpan(12));
		i4 = (i4 & int.MaxValue) % 29 << 16 | i4 & int.MinValue;
		return new([i1, i2, i3, i4]);
	}

	[TestMethod]
	public void TestEquals()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 5000; i++)
		{
			bytes.FillInPlace(random.Next(9), _ => (byte)random.Next(256));
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random);
			Deccomplex mc = new(m, m2);
			LongDeccomplex lmc = new(m, m2);
			ProcessA(lmc, mc);
		}
		void ProcessA(LongDeccomplex lmc, Deccomplex mc)
		{
			dynamic num = lmc;
			ProcessB(lmc, mc, num);
			num = lmc + 1;
			if (num.Real <= decimal.MaxValue)
				ProcessB(lmc, mc, num);
			num = lmc - 1;
			if (num.Real >= decimal.MinValue)
				ProcessB(lmc, mc, num);
			num = lmc * 2;
			if (num.Real is >= (dynamic)decimal.MinValue and <= decimal.MaxValue
				&& num.Imaginary is >= (dynamic)decimal.MinValue and <= decimal.MaxValue)
				ProcessB(lmc, mc, num);
			num = lmc / 2;
			ProcessB(lmc, mc, num);
			num = lmc * 3;
			if (num.Real is >= (dynamic)decimal.MinValue and <= decimal.MaxValue
				&& num.Imaginary is >= (dynamic)decimal.MinValue and <= decimal.MaxValue)
				ProcessB(lmc, mc, num);
			num = lmc / 3;
			ProcessB(lmc, mc, num);
			num = (byte)0;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = (short)0;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = (ushort)0;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = 0;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = 0u;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = 0L;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = 0uL;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = MpuT.Zero;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), num.Equals(lmc));
			num = MpzT.Zero;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), num.Equals(lmc));
			num = 0f;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = 0d;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num), lmc.Equals((object)num));
			num = Deccomplex.Zero;
			Assert.AreEqual(lmc.Equals(mc) && num.Equals(mc), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(mc) && num.Equals(mc), lmc.Equals((object)num));
			Assert.AreEqual(lmc.Equals(mc) && num.Equals(mc), num.Equals(lmc));
		}
		void ProcessB(LongDeccomplex lmc, Deccomplex mc, dynamic num)
		{
			dynamic num2 = (byte)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (short)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (ushort)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (int)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (uint)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (long)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (ulong)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (MpzT)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), num2.Equals(lmc));
			num2 = (float)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (double)num.Real;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (System.Numerics.Complex)num;
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && mc.Equals(num2), lmc.Equals((object)num2));
			num2 = (Deccomplex)num;
			Assert.AreEqual(lmc.Equals(mc) && num2.Equals(mc), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(mc) && num2.Equals(mc), lmc.Equals((object)num2));
		}
	}

	[TestMethod]
	public void TestInverseTrigonometry()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		for (var i = 0; i < 3000; i++)
		{
			var m = (decimal)random.NextDouble() * (random.Next(2) == 0 ? -1 : 1);
			var m2 = (decimal)random.NextDouble() * (random.Next(2) == 0 ? -1 : 1);
			Deccomplex mc = new(m, m2);
			LongDeccomplex lmc = new(mc, MantissaLength);
			var mc2 = mc.Asin();
			var lmc2 = lmc.Asin();
			var mc3 = mc.Acos();
			var lmc3 = lmc.Acos();
			var mc4 = mc.Atan();
			var lmc4 = lmc.Atan();
			Assert.IsLessThanOrEqualTo(Max(Deccomplex.Abs(mc2), 1m).ShiftDec(-20),
				Deccomplex.Abs(mc2 - (Deccomplex)lmc2));
			Assert.IsLessThanOrEqualTo(Max(Deccomplex.Abs(mc3), 1m).ShiftDec(-20),
				Deccomplex.Abs(mc3 - (Deccomplex)lmc3));
			Assert.IsLessThanOrEqualTo(Max(Deccomplex.Abs(mc4), 1m).ShiftDec(-20),
				Deccomplex.Abs(mc4 - (Deccomplex)lmc4));
		}
	}

	[TestMethod]
	public void TestLog()
	{
		Assert.AreEqual(Deccomplex.Zero, Deccomplex.One.Log());
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 10000; i++)
		{
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random);
			Deccomplex mc = new(m, m2);
			LongDeccomplex lmc = new(mc, MantissaLength);
			if (Deccomplex.IsNaN(mc))
				Assert.IsTrue(Deccomplex.IsNaN(mc.Log()));
			else if (mc.IsZero())
				Assert.IsTrue(lmc.IsZero());
			else if (lmc.Abs() > decimal.MaxValue)
				Assert.IsTrue(((LongDeccomplex)mc).Abs() > decimal.MaxValue);
			else
			{
				var log = mc.Log();
				Assert.IsLessThanOrEqualTo(Max(log.Abs(), 1).ShiftDec(-28), (log - (Deccomplex)lmc.Log()).Abs());
			}
		}
	}

	[TestMethod]
	public void TestParse()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		Assert.AreEqual(new(1m, 2m), Deccomplex.Parse("(1, 2)", CultureInfo.InvariantCulture));
		Assert.AreEqual(new(1.5m, 2m), Deccomplex.Parse("(1.5, 2)", CultureInfo.InvariantCulture));
		Assert.AreEqual(new(-1m, -2m), Deccomplex.Parse("(-1, -2)", CultureInfo.InvariantCulture));
		Assert.AreEqual(new(1m, 2m), Deccomplex.Parse("(1e0, 2E0)", CultureInfo.InvariantCulture));
		Assert.AreEqual(new(1.5m, 2m), Deccomplex.Parse("(1.5E0, 2)", NumberStyles.Float, CultureInfo.InvariantCulture));
		// грани минимальной длины — ровно 6 символов:
		Assert.AreEqual(new(1m, 2m), Deccomplex.Parse("(1, 2)", CultureInfo.InvariantCulture));
		Assert.AreEqual(new(1.5m, 2m), Deccomplex.Parse("(1,5, 2)", new CultureInfo("ru-RU")));
		Assert.AreEqual(new(1m, 2.5m), Deccomplex.Parse("(1, 2,5)", new CultureInfo("ru-RU")));
		Assert.AreEqual(new(1.5m, 2.5m), Deccomplex.Parse("(1,5, 2,5)", new CultureInfo("ru-RU")));
		Assert.AreEqual(new(1m, 2.3m), Deccomplex.Parse("(1, 2,3)", new CultureInfo("ru-RU")));
		Assert.AreEqual(new(1m, 2m), Deccomplex.Parse("( 1, 2)", NumberStyles.Float, CultureInfo.InvariantCulture));
		Assert.AreEqual(new(1m, 2m), Deccomplex.Parse("(1, 2 )", NumberStyles.Float, CultureInfo.InvariantCulture));
		Assert.AreEqual(new(1m, 2m), Deccomplex.Parse("(1 , 2)", NumberStyles.Float, CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("( 1, 2)",
			NumberStyles.None, CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1,  2)",
			NumberStyles.None, CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1, 2) ",
			NumberStyles.None, CultureInfo.InvariantCulture));
		Deccomplex[] edgeCases = [new(0m, 0m), new(1m, 0m), new(0m, 1m)];
		foreach (var z in edgeCases)
			Assert.AreEqual(z, Deccomplex.Parse(z.ToString(), CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse(" ", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("()", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1,)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(,2)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1, )", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1, 2", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("1, 2)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1,2)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1, 2, 3)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1, 2, 3, 4)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1.5.2, 2)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1E, 2)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1, E2)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1, 2)x", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("x(1, 2)", CultureInfo.InvariantCulture));
		Assert.ThrowsExactly<FormatException>(() => Deccomplex.Parse("(1E, 2)", CultureInfo.InvariantCulture));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 10000; i++)
		{
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random);
			Deccomplex mc = new(m, m2);
			var lmc2 = Deccomplex.Parse(mc.ToString("G" + MantissaLength));
			Assert.IsTrue(mc.Equals(lmc2));
		}
	}

	[TestMethod]
	public void TestPower()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		var complexThree = new Deccomplex(3m, 0m);
		Assert.AreEqual(Deccomplex.One, complexThree.Power(Deccomplex.Zero));
		Assert.AreEqual(complexThree, complexThree.Power(Deccomplex.One));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 5000; i++)
		{
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random);
			Deccomplex mc = new(m, m2);
			if (((LongDeccomplex)mc).Abs() > decimal.MaxValue)
				Assert.IsTrue(((LongDeccomplex)mc).Abs() > decimal.MaxValue);
			else if (!mc.IsZero())
				mc = mc.Log10();
			LongDeccomplex lmc = new(mc, MantissaLength);
			if (Deccomplex.IsNaN(mc))
				Assert.IsTrue(Deccomplex.IsNaN(complexThree.Power(mc)));
			else
			{
				var pow = Deccomplex.Power(new(3m, 0m), mc);
				Assert.IsLessThanOrEqualTo(Max(pow.Abs(), 1m).ShiftDec(-28),
					(pow - (Deccomplex)LongDeccomplex.Power(complexThree, lmc)).Abs());
			}
		}
	}

	[TestMethod]
	public void TestReciproc()
	{
		Assert.AreEqual(Deccomplex.One, Deccomplex.One.Reciproc());
		Assert.ThrowsExactly<DivideByZeroException>(() => Deccomplex.Zero.Reciproc());
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 100000; i++)
		{
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random);
			Deccomplex mc = new(m, m2);
			LongDeccomplex lmc = new(mc, MantissaLength);
			if (mc.IsZero() || lmc.Abs() > decimal.MaxValue / 2 || lmc.Reciproc().Abs() > 1e15m)
				continue;
			else
			{
				var reciproc = mc.Reciproc();
				Assert.IsLessThanOrEqualTo(Max(reciproc.Abs().Power(1.5m), 1).ShiftDec(-20), (reciproc - (Deccomplex)lmc.Reciproc()).Abs());
			}
		}
	}

	[TestMethod]
	public void TestShifts()
	{
		Assert.AreEqual(Deccomplex.Zero, Deccomplex.Zero << 3);
		Assert.AreEqual(Deccomplex.Zero, Deccomplex.Zero >> 3);
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 100000; i++)
		{
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random);
			Deccomplex mc = new(m, m2);
			LongDeccomplex lmc = new(mc, MantissaLength);
			var shiftAmount = random.Next(27);
			if ((lmc << shiftAmount).Abs() <= decimal.MaxValue)
				Assert.AreEqual(mc << shiftAmount, (Deccomplex)(lmc << shiftAmount));
			Assert.AreEqual(mc >> shiftAmount, (Deccomplex)(lmc >> shiftAmount));
		}
	}

	[TestMethod]
	public void TestSqrt()
	{
		Assert.AreEqual(Deccomplex.Zero, Deccomplex.Zero.Sqrt());
		Assert.AreEqual(Deccomplex.One, Deccomplex.One.Sqrt());
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 10000; i++)
		{
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random);
			Deccomplex mc = new(m, m2);
			LongDeccomplex lmc = new(mc, MantissaLength);
			if (Deccomplex.IsNaN(mc))
				Assert.IsTrue(Deccomplex.IsNaN(Deccomplex.Sqrt(mc)));
			else if (lmc.Abs() > decimal.MaxValue)
				Assert.IsTrue(((LongDeccomplex)mc).Abs() > decimal.MaxValue);
			else
			{
				var sqrt = mc.Sqrt();
				Assert.IsLessThanOrEqualTo(Max(sqrt.Abs(), 1m).ShiftDec(-19), (sqrt - (Deccomplex)lmc.Sqrt()).Abs());
			}
		}
	}

	[TestMethod]
	public void TestSumming()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		List<UnsignedLongReal> ulrList = [];
		List<UnsignedLongDecimal> ulmList = [];
		List<LongReal> lrList = [];
		List<LongDecimal> lmList = [];
		List<Complex> cList = [];
		List<Deccomplex> mcList = [];
		List<LongComplex> lcList = [];
		List<LongDeccomplex> lmcList = [];
		for (var i = 0; i < 1000; i++)
		{
			var length = random.Next(21);
			ulrList.Clear();
			ulmList.Clear();
			lrList.Clear();
			lmList.Clear();
			cList.Clear();
			mcList.Clear();
			lcList.Clear();
			lmcList.Clear();
			for (var j = 0; j < length; j++)
			{
				bytes.FillInPlace(random.Next(300), _ => (byte)random.Next(256));
				var order = RandomOrder();
				if (order < 0)
					bytes.Resize(Max(bytes.FindLastIndex(x => x != 0), 0) + 1);
				else
					bytes.ResizeLeft(Max(bytes.Length, 1) - Max(bytes.FindIndex(x => x != 0), 0));
				UnsignedLongReal ulr = new(bytes.AsSpan(), order, MantissaLength);
				ulrList.Add(ulr);
				bytes.FillInPlace(random.Next(500), _ => (byte)random.Next(256));
				order = RandomOrder();
				if (order < 0)
					bytes.Resize(Max(bytes.FindLastIndex(x => x != 0), 0) + 1);
				else
					bytes.ResizeLeft(Max(bytes.Length, 1) - Max(bytes.FindIndex(x => x != 0), 0));
				UnsignedLongDecimal ulm = new(bytes.AsSpan(), order, MantissaLength);
				ulmList.Add(ulm);
				bytes.FillInPlace(random.Next(300), _ => (byte)random.Next(256));
				order = RandomOrder();
				if (order < 0)
					bytes.Resize(Max(bytes.FindLastIndex(x => x != 0), 0) + 1);
				else
					bytes.ResizeLeft(Max(bytes.Length, 1) - Max(bytes.FindIndex(x => x != 0), 0));
				LongReal lr = new(bytes.AsSpan(), order, MantissaLength);
				lrList.Add(lr);
				bytes.FillInPlace(random.Next(500), _ => (byte)random.Next(256));
				order = RandomOrder();
				if (order < 0)
					bytes.Resize(Max(bytes.FindLastIndex(x => x != 0), 0) + 1);
				else
					bytes.ResizeLeft(Max(bytes.Length, 1) - Max(bytes.FindIndex(x => x != 0), 0));
				LongDecimal lm = new(bytes.AsSpan(), order, MantissaLength);
				lmList.Add(lm);
				bytes.FillInPlace(random.Next(9), _ => (byte)random.Next(256));
				if (random.Next(2) == 0)
					bytes.Resize(8);
				else
					bytes.ResizeLeft(8);
				var r = BitConverter.ToDouble(bytes.AsSpan());
				bytes.FillInPlace(random.Next(9), _ => (byte)random.Next(256));
				if (random.Next(2) == 0)
					bytes.Resize(8);
				else
					bytes.ResizeLeft(8);
				var r2 = BitConverter.ToDouble(bytes.AsSpan());
				Complex c = new(r, r2);
				cList.Add(c);
				var m = ConstructDecimal(bytes, random) / length;
				var m2 = ConstructDecimal(bytes, random) / length;
				Deccomplex mc = new(m, m2);
				mcList.Add(mc);
				bytes.FillInPlace(random.Next(300), _ => (byte)random.Next(256));
				order = RandomOrder();
				if (order < 0)
					bytes.Resize(Max(bytes.FindLastIndex(x => x != 0), 0) + 1);
				else
					bytes.ResizeLeft(Max(bytes.Length, 1) - Max(bytes.FindIndex(x => x != 0), 0));
				LongReal lr2 = new(bytes.AsSpan(), order, MantissaLength);
				LongComplex lc = new(lr, lr2);
				lcList.Add(lc);
				bytes.FillInPlace(random.Next(500), _ => (byte)random.Next(256));
				order = RandomOrder();
				if (order < 0)
					bytes.Resize(Max(bytes.FindLastIndex(x => x != 0), 0) + 1);
				else
					bytes.ResizeLeft(Max(bytes.Length, 1) - Max(bytes.FindIndex(x => x != 0), 0));
				LongDecimal lm2 = new(bytes.AsSpan(), order, MantissaLength);
				LongDeccomplex lmc = new(lm, lm2);
				lmcList.Add(lmc);
			}
			UnsignedLongReal ulrSum = new(0, MantissaLength);
			UnsignedLongDecimal ulmSum = new(0, MantissaLength);
			LongReal lrSum = new(0, MantissaLength);
			LongDecimal lmSum = new(0, MantissaLength);
			Complex cSum = new(0d, 0d);
			Deccomplex mcSum = new(0m, 0m);
			LongComplex lcSum = new(0, MantissaLength);
			LongDeccomplex lmcSum = new(0, MantissaLength);
			for (var j = 0; j < ulrList.Length; j++)
			{
				ulrSum += ulrList[j];
				ulmSum += ulmList[j];
				lrSum += lrList[j];
				lmSum += lmList[j];
				cSum += cList[j];
				mcSum += mcList[j];
				lcSum += lcList[j];
				lmcSum += lmcList[j];
			}
			Assert.AreEqual(ulrSum, ulrList.Sum());
			Assert.AreEqual(ulmSum, ulmList.Sum());
			Assert.AreEqual(lrSum, lrList.Sum());
			Assert.AreEqual(lmSum, lmList.Sum());
			Assert.AreEqual(cSum, cList.Sum());
			Assert.AreEqual(mcSum, mcList.Sum());
			Assert.AreEqual(lcSum, lcList.Sum());
			Assert.AreEqual(lmcSum, lmcList.Sum());
		}
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestToByteArray()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 250000; i++)
		{
			var order = RandomOrder();
			Deccomplex mc = random.Next(1000) switch
			{
				0 => new(0m, 0m),
				_ => new(ConstructDecimal(bytes, random), ConstructDecimal(bytes, random)),
			};
			Deccomplex dc2 = new(mc.ToByteArray(order), order);
			Assert.IsTrue(Deccomplex.IsNaN(mc) && Deccomplex.IsNaN(dc2) || mc.Equals(dc2));
		}
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestToDefaultComplex()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 5000000; i++)
		{
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random);
			System.Numerics.Complex nc = new(m.ToReal(), m2.ToReal());
			Deccomplex mc = new(m, m2);
			Assert.AreEqual(nc, (System.Numerics.Complex)mc);
		}
	}

	[TestMethod]
	public void TestToString()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		Deccomplex complex = new(1m.Shift(0), 2m.Shift(0));
		Assert.AreEqual("(1.000000E+000, 2.000000E+000)", complex.ToString("E6"));
		complex = new(1.5m, -2.5m);
		Assert.AreEqual("(1.500000E+000, -2.500000E+000)", complex.ToString("E6"));
		complex = new(3m.Shift(3), 5m.Shift(-2));
		Assert.AreEqual("(2.400000E+001, 1.250000E+000)", complex.ToString("E6"));
		// нулевые и знаковые края компонентов:
		complex = new(-3, 0);
		Assert.AreEqual("(-3.000000E+000, 0.000000E+000)", complex.ToString("E6"));
		complex = new(0, -1);
		Assert.AreEqual("(0.000000E+000, -1.000000E+000)", complex.ToString("E6"));
		// канон нуля и спецзначений — здесь фиксируется решение о формате:
		Assert.AreEqual("(0, 0)", new Deccomplex(0m, 0m).ToString());
		complex = new(decimal.MaxValue, decimal.MinValue);
		Assert.AreEqual($"({decimal.MaxValue.ToString("N6")}, {decimal.MinValue.ToString("N6")})", complex.ToString("N6"));
		foreach (var (number, format, en, ru, de) in CultureTestData())
		{
			Assert.AreEqual(en, number.ToString(format, CultureInfo.GetCultureInfo("en-US")));
			Assert.AreEqual(ru, number.ToString(format, CultureInfo.GetCultureInfo("ru-RU")));
			Assert.AreEqual(de, number.ToString(format, CultureInfo.GetCultureInfo("de-DE")));
		}
	}

	private static G.IEnumerable<(Deccomplex number, string format, string en, string ru, string de)> CultureTestData()
	{
		yield return (new(15m.Shift(12), 2), "F2",
			"(61440.00, 2.00)", "(61440,00, 2,00)", "(61440,00, 2,00)");
		yield return (new(-987m.Shift(-8), -1), "E3",
			"(-3.855E+000, -1.000E+000)", "(-3,855E+000, -1,000E+000)", "(-3,855E+000, -1,000E+000)");
		yield return (new(123456.789m, 1.5m), "N5",
			"(123,456.78900, 1.50000)", "(123\x00A0456,78900, 1,50000)", "(123.456,78900, 1,50000)");
		yield return (new(1.23456789e-4m, 2.5e-3m), "F6",
			"(0.000123, 0.002500)", "(0,000123, 0,002500)", "(0,000123, 0,002500)");
	}

	[TestMethod]
	public void TestTrigonometry()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - Deccomplex.Zero.Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (1 - (Deccomplex.Pi >> 1).Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - Deccomplex.Pi.Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (-1 - (3 * Deccomplex.Pi >> 1).Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - (Deccomplex.Pi << 1).Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (-1 - (-Deccomplex.Pi >> 1).Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - (-Deccomplex.Pi).Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (1 - (-3 * Deccomplex.Pi >> 1).Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - (-Deccomplex.Pi << 1).Sin()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (1 - Deccomplex.Zero.Cos()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - (Deccomplex.Pi >> 1).Cos()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (-1 - Deccomplex.Pi.Cos()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - (3 * Deccomplex.Pi >> 1).Cos()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (1 - (Deccomplex.Pi << 1).Cos()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - (-Deccomplex.Pi >> 1).Cos()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (-1 - (-Deccomplex.Pi).Cos()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (0 - (-3 * Deccomplex.Pi >> 1).Cos()).Abs());
		Assert.IsLessThanOrEqualTo(1m.ShiftDec(-28), (1 - (-Deccomplex.Pi << 1).Cos()).Abs());
		for (var i = 0; i < 5000; i++)
		{
			var m = ConstructDecimal(bytes, random);
			var m2 = ConstructDecimal(bytes, random) / decimal.MaxValue;
			Deccomplex mc = new(m, m2);
			LongDeccomplex lmc = new(mc, MantissaLength);
			if (Deccomplex.IsNaN(mc))
			{
				Assert.IsTrue(Deccomplex.IsNaN(mc.Sin()));
				Assert.IsTrue(Deccomplex.IsNaN(mc.Cos()));
				Assert.IsTrue(Deccomplex.IsNaN(mc.Tan()));
				continue;
			}
			var lsin = lmc.Sin();
			if (lsin.Abs() > decimal.MaxValue)
				Assert.IsTrue(((LongDeccomplex)mc).Sin().Abs() > decimal.MaxValue);
			else
			{
				var sin = mc.Sin();
				Assert.IsLessThanOrEqualTo(Max(sin.Abs(), 1m).ShiftDec(-28), (sin - (Deccomplex)lsin).Abs());
			}
			var lcos = lmc.Cos();
			if (lcos.Abs() > decimal.MaxValue)
				Assert.IsTrue(((LongDeccomplex)mc).Cos().Abs() > decimal.MaxValue);
			else
			{
				var cos = mc.Cos();
				Assert.IsLessThanOrEqualTo(Max(cos.Abs(), 1m).ShiftDec(-28), (cos - (Deccomplex)lcos).Abs());
			}
			var ltan = lmc.Tan();
			if (lsin.Abs() > decimal.MaxValue || lcos.Abs() > decimal.MaxValue || ltan.Abs() > decimal.MaxValue)
				Assert.IsTrue(((LongDeccomplex)mc).Sin().Abs() > decimal.MaxValue
					|| ((LongDeccomplex)mc).Cos().Abs() > decimal.MaxValue
					|| ((LongDeccomplex)mc).Tan().Abs() > decimal.MaxValue);
			else
			{
				var tan = mc.Tan();
				Assert.IsLessThanOrEqualTo(Max(tan.Abs().Power(1.5m), 1m).ShiftDec(-26), (tan - (Deccomplex)ltan).Abs());
			}
		}
	}
}
