using System;
using System.Collections.Generic;
using System.Text;

namespace Demo04.AbstractClassVsInterface
{
	internal interface IBonus
	{
		// Signature For Prop
		public BonusType BonusType { get;  }
		decimal CalcBonus();
	}
}
