using System;
using System.Runtime.InteropServices;

internal static class Class2612
{
	[Flags]
	private enum Enum28
	{

	}

	private struct ANIMATIONINFO
	{
		public uint uint_0 = smethod_0();

		private int int_0;

		public bool Boolean_0
		{
			get
			{
				if (int_0 == 0)
				{
					return false;
				}
				return true;
			}
			set
			{
				if (value)
				{
					int_0 = 1;
				}
				else
				{
					int_0 = 0;
				}
			}
		}

		public ANIMATIONINFO(bool bool_0)
		{
			if (bool_0)
			{
				int_0 = 1;
			}
			else
			{
				int_0 = 0;
			}
		}

		public static uint smethod_0()
		{
			return (uint)Marshal.SizeOf(typeof(ANIMATIONINFO));
		}
	}

	private enum Enum29 : uint
	{

	}

	private const uint uint_0 = 1u;

	private const uint uint_1 = 2u;

	private const uint uint_2 = 3u;

	private const uint uint_3 = 4u;

	private const uint uint_4 = 5u;

	private const uint uint_5 = 6u;

	private const uint uint_6 = 10u;

	private const uint uint_7 = 11u;

	private const uint uint_8 = 12u;

	private const uint uint_9 = 13u;

	private const uint uint_10 = 14u;

	private const uint uint_11 = 15u;

	private const uint uint_12 = 16u;

	private const uint uint_13 = 17u;

	private const uint uint_14 = 18u;

	private const uint uint_15 = 19u;

	private const uint uint_16 = 20u;

	private const uint uint_17 = 21u;

	private const uint uint_18 = 22u;

	private const uint uint_19 = 23u;

	private const uint uint_20 = 24u;

	private const uint uint_21 = 25u;

	private const uint uint_22 = 26u;

	private const uint uint_23 = 27u;

	private const uint uint_24 = 28u;

	private const uint uint_25 = 29u;

	private const uint uint_26 = 30u;

	private const uint uint_27 = 31u;

	private const uint uint_28 = 32u;

	private const uint uint_29 = 33u;

	private const uint uint_30 = 34u;

	private const uint uint_31 = 35u;

	private const uint uint_32 = 36u;

	private const uint uint_33 = 37u;

	private const uint uint_34 = 38u;

	private const uint uint_35 = 41u;

	private const uint uint_36 = 42u;

	private const uint uint_37 = 43u;

	private const uint uint_38 = 44u;

	private const uint uint_39 = 45u;

	private const uint uint_40 = 46u;

	private const uint uint_41 = 47u;

	private const uint uint_42 = 48u;

	private const uint uint_43 = 49u;

	private const uint uint_44 = 66u;

	private const uint uint_45 = 67u;

	private const uint uint_46 = 68u;

	private const uint uint_47 = 69u;

	private const uint uint_48 = 70u;

	private const uint uint_49 = 71u;

	private const uint uint_50 = 72u;

	private const uint uint_51 = 73u;

	private const uint uint_52 = 74u;

	private const uint uint_53 = 75u;

	private const uint uint_54 = 76u;

	private const uint uint_55 = 77u;

	private const uint uint_56 = 78u;

	private const uint uint_57 = 79u;

	private const uint uint_58 = 80u;

	private const uint uint_59 = 81u;

	private const uint uint_60 = 82u;

	private const uint uint_61 = 83u;

	private const uint uint_62 = 84u;

	private const uint uint_63 = 85u;

	private const uint uint_64 = 86u;

	private const uint uint_65 = 88u;

	private const uint uint_66 = 89u;

	private const uint uint_67 = 90u;

	private const uint uint_68 = 91u;

	private const uint uint_69 = 92u;

	private const uint uint_70 = 93u;

	private const uint uint_71 = 94u;

	private const uint uint_72 = 97u;

	private const uint uint_73 = 50u;

	private const uint uint_74 = 51u;

	private const uint uint_75 = 52u;

	private const uint uint_76 = 53u;

	private const uint uint_77 = 54u;

	private const uint uint_78 = 55u;

	private const uint uint_79 = 56u;

	private const uint uint_80 = 57u;

	private const uint uint_81 = 58u;

	private const uint uint_82 = 59u;

	private const uint uint_83 = 60u;

	private const uint uint_84 = 61u;

	private const uint uint_85 = 62u;

	private const uint uint_86 = 63u;

	private const uint uint_87 = 64u;

	private const uint uint_88 = 65u;

	private const uint uint_89 = 95u;

	private const uint uint_90 = 96u;

	private const uint uint_91 = 98u;

	private const uint uint_92 = 99u;

	private const uint uint_93 = 100u;

	private const uint uint_94 = 101u;

	private const uint uint_95 = 102u;

	private const uint uint_96 = 103u;

	private const uint uint_97 = 104u;

	private const uint uint_98 = 105u;

	private const uint uint_99 = 106u;

	private const uint uint_100 = 107u;

	private const uint uint_101 = 110u;

	private const uint uint_102 = 111u;

	private const uint uint_103 = 112u;

	private const uint uint_104 = 113u;

	private const uint uint_105 = 114u;

	private const uint uint_106 = 115u;

	private const uint uint_107 = 4096u;

	private const uint uint_108 = 4097u;

	private const uint uint_109 = 4098u;

	private const uint uint_110 = 4099u;

	private const uint uint_111 = 4100u;

	private const uint uint_112 = 4101u;

	private const uint uint_113 = 4102u;

	private const uint uint_114 = 4103u;

	private const uint uint_115 = 4104u;

	private const uint uint_116 = 4105u;

	private const uint uint_117 = 4106u;

	private const uint uint_118 = 4107u;

	private const uint uint_119 = 4106u;

	private const uint uint_120 = 4107u;

	private const uint uint_121 = 4108u;

	private const uint uint_122 = 4109u;

	private const uint uint_123 = 4110u;

	private const uint uint_124 = 4111u;

	private const uint uint_125 = 4114u;

	private const uint uint_126 = 4115u;

	private const uint uint_127 = 4116u;

	private const uint uint_128 = 4117u;

	private const uint uint_129 = 4118u;

	private const uint uint_130 = 4119u;

	private const uint uint_131 = 4120u;

	private const uint uint_132 = 4121u;

	private const uint uint_133 = 4122u;

	private const uint uint_134 = 4123u;

	private const uint uint_135 = 4124u;

	private const uint uint_136 = 4125u;

	private const uint uint_137 = 4126u;

	private const uint uint_138 = 4127u;

	private const uint uint_139 = 4128u;

	private const uint uint_140 = 4129u;

	private const uint uint_141 = 4130u;

	private const uint uint_142 = 4131u;

	private const uint uint_143 = 4132u;

	private const uint uint_144 = 4133u;

	private const uint uint_145 = 4134u;

	private const uint uint_146 = 4135u;

	private const uint uint_147 = 4158u;

	private const uint uint_148 = 4159u;

	private const uint uint_149 = 8192u;

	private const uint uint_150 = 8193u;

	private const uint uint_151 = 8194u;

	private const uint uint_152 = 8195u;

	private const uint uint_153 = 8196u;

	private const uint uint_154 = 8197u;

	private const uint uint_155 = 8198u;

	private const uint uint_156 = 8199u;

	private const uint uint_157 = 8200u;

	private const uint uint_158 = 8201u;

	private const uint uint_159 = 8202u;

	private const uint uint_160 = 8203u;

	private const uint uint_161 = 8204u;

	private const uint uint_162 = 8205u;

	private const uint uint_163 = 8206u;

	private const uint uint_164 = 8207u;

	private const uint uint_165 = 8208u;

	private const uint uint_166 = 8209u;

	private const uint uint_167 = 8210u;

	private const uint uint_168 = 8211u;

	public static bool Boolean_0
	{
		get
		{
			ANIMATIONINFO pvParam = new ANIMATIONINFO(bool_0: false);
			SystemParametersInfo((Enum29)72u, ANIMATIONINFO.smethod_0(), ref pvParam, (Enum28)0);
			return pvParam.Boolean_0;
		}
		set
		{
			ANIMATIONINFO pvParam = new ANIMATIONINFO(value);
			SystemParametersInfo((Enum29)73u, ANIMATIONINFO.smethod_0(), ref pvParam, (Enum28)2);
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SystemParametersInfo(Enum29 uiAction, uint uiParam, ref ANIMATIONINFO pvParam, Enum28 fWinIni);
}
