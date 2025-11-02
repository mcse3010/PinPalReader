using System;
using System.Collections.Generic;
using System.Text;

namespace PinPalReader
{
    public static class PinFlags
    {
        public const int FLAG_BALL1_BOWLED = 0x1;
        public const int FLAG_BALL2_BOWLED = 0x2;
        public const int FLAG_STRIKE = 0x4;
        public const int FLAG_SPARE = 0x8;
        public const int FLAG_OPEN = 0x10;
        public const int FLAG_SCORE_VALID = 0x20;
        public const int FLAG_BALL1_PINS_VALID = 0x40;
        public const int FLAG_BALL2_PINS_VALID = 0x80;
        public const int FLAG_SPLIT = 0x100;


        public const int ALL_PINS_STANDING = 0x3ff;
        public const int PIN1_MASK = 0x0003ff;
        public const int PIN2_MASK = 0x0ffc00;
        public const int PIN2_SHIFT = 10;
        public const int SCORE1_MASK = 0x00f;
        public const int SCORE2_MASK = 0x0f0;
        public const int SCORE2_SHIFT = 4;

        public const int PIN_1 = 0b0000000001;
        public const int PIN_2 = 0b0000000010;
        public const int PIN_3 = 0b0000000100;
        public const int PIN_4 = 0b0000001000;
        public const int PIN_5 = 0b0000010000;
        public const int PIN_6 = 0b0000100000;
        public const int PIN_7 = 0b0001000000;
        public const int PIN_8 = 0b0010000000;
        public const int PIN_9 = 0b0100000000;
        public const int PIN_10 = 0b1000000000;
    }

    public class PinCalculator
    {
        /// <summary>
        /// Returns a 10 pin 
        /// </summary>
        /// <param name="frame"></param>
        /// <param name="firstBall">True for first ball, false for the second ball of the frame</param>
        /// <returns></returns>
        public List<int> StandingPinsForFrame(Frame frame, bool firstBall)
        {
            if ((frame.Flags & PinFlags.FLAG_BALL2_BOWLED) != PinFlags.FLAG_BALL2_BOWLED && !firstBall)
            {
                throw new InvalidOperationException("Second ball");
            }
        }
    }
}
