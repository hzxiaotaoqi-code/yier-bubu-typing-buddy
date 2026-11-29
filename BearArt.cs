using System;
using System.Windows;
using System.Windows.Media;

namespace BearDesk
{
    internal static class BearArt
    {
        private static readonly Brush Outline = ColorOf("#512A28");
        private static readonly Brush White = ColorOf("#FFFEFE");
        private static readonly Brush Tan = ColorOf("#CEA78F");
        private static readonly Brush DarkTan = ColorOf("#3C241B");
        private static readonly Brush Pink = ColorOf("#F8C3B8");
        private static readonly Brush Peach = ColorOf("#EBC192");
        private static readonly Brush StandingPink = ColorOf("#FAD9D7");
        private static readonly Brush StandingPeach = ColorOf("#F0BFA8");
        private static readonly Brush MouthInterior = ColorOf("#F3959D");
        private static readonly Brush EarRim = ColorOf("#DEA98D");
        private static readonly Brush EarCore = ColorOf("#654035");
        private static readonly Pen Line = RoundPen(Outline, 3.6);
        private static readonly Pen MouthLine = RoundPen(Outline, 3.3);
        private static readonly Pen BrownMouthLine = RoundPen(DarkTan, 2.9);
        private static readonly Pen BrownBrowLine = RoundPen(DarkTan, 3.1);

        private const double Middle = 176;
        private const double Sole = 330;
        private const double DeskBaseLift = -6;
        // Cubics measured along the supplied front and side contour, normalized
        // to a 224-unit front width. The frontal left half mirrors its right half.
        private static readonly double[,] FrontRight =
        {
            { 189.1, 44.9, 202.2, 46.5, 214.9, 50.6 },
            { 227.6, 54.7, 239.9, 61.2, 250.3, 70.3 },
            { 260.6, 79.4, 269.2, 90.8, 275.1, 103.5 },
            { 281.1, 116.3, 284.3, 130.3, 285.5, 144.6 },
            { 286.2, 152.6, 284.9, 160.4, 285.3, 168.8 },
            { 285.6, 176.6, 288.8, 185.8, 287.9, 194.4 },
            { 286.3, 210.1, 274.0, 222.2, 259.4, 228.0 },
            { 243.9, 234.3, 227.8, 235.6, 214.2, 236.9 },
            { 200.6, 238.2, 188.4, 239.1, 176.0, 239.1 },
        };

        private static readonly double[,] Profile =
        {
            { 188.9, 44.6, 201.6, 47.1, 214.0, 51.2 },
            { 226.4, 55.3, 238.1, 61.9, 248.3, 70.7 },
            { 258.5, 79.4, 266.0, 91.1, 271.5, 103.4 },
            { 277.1, 115.8, 280.9, 129.2, 281.1, 143.0 },
            { 281.2, 150.6, 281.7, 158.4, 280.9, 166.2 },
            { 280.2, 173.5, 282.8, 181.9, 283.7, 190.9 },
            { 285.3, 207.4, 274.2, 220.7, 259.6, 226.6 },
            { 244.0, 232.9, 227.7, 233.5, 214.3, 235.5 },
            { 200.9, 237.4, 188.2, 236.2, 176.0, 236.2 },
            { 163.8, 236.2, 151.9, 234.4, 138.8, 232.8 },
            { 125.6, 231.3, 111.8, 227.1, 100.0, 219.0 },
            { 89.0, 211.4, 79.6, 200.7, 74.8, 188.0 },
            { 72.2, 181.1, 70.5, 173.9, 69.4, 166.6 },
            { 68.1, 158.8, 67.7, 150.8, 68.5, 143.0 },
            { 69.9, 128.9, 73.3, 115.4, 78.5, 102.6 },
            { 83.7, 89.8, 92.0, 78.2, 102.7, 69.6 },
            { 113.3, 61.1, 125.3, 54.6, 137.9, 50.9 },
            { 150.4, 47.1, 163.1, 44.6, 176.0, 44.6 },
        };

        private static readonly Geometry FrontHead = HeadAt(0);
        private static readonly Geometry SideHead = HeadAt(1);
        private static readonly Geometry StandingFrontHead = HeadAt(0, true);
        private static readonly Geometry StandingSideHead = HeadAt(1, true);

        private static readonly Geometry FrontBody = Path(context =>
        {
            context.BeginFigure(new Point(131, 225), true, true);
            Curve(context, 119, 231, 110, 243, 107, 259);
            Curve(context, 103, 275, 105, 287, 111, 300);
            Curve(context, 124, 326, 228, 326, 241, 300);
            Curve(context, 247, 287, 249, 275, 245, 259);
            Curve(context, 242, 243, 233, 231, 221, 225);
            Curve(context, 194, 214, 158, 214, 131, 225);
        });
        private static readonly Geometry StandingNeck = StandingBody(0, 0);
        private static readonly Geometry BrownFrontOutline = OpenNeck(FrontHead, FrontBody);
        private static readonly Geometry BrownSideOutline = OpenNeck(SideHead, FrontBody);
        private static readonly Geometry BrownStandingFrontOutline = OpenNeck(StandingFrontHead, StandingNeck);
        private static readonly Geometry BrownStandingSideOutline = OpenNeck(StandingSideHead, StandingNeck);

        private static readonly Geometry Collar = Path(context =>
        {
            context.BeginFigure(new Point(107, 229), true, true);
            Curve(context, 133, 235, 153, 236, 176, 236);
            Curve(context, 199, 236, 219, 235, 245, 229);
            Curve(context, 235, 241, 211, 246, 185, 246);
            Curve(context, 194, 253, 195, 264, 185, 264);
            Curve(context, 181, 264, 177, 261, 176, 257);
            Curve(context, 175, 261, 171, 264, 167, 264);
            Curve(context, 157, 264, 158, 253, 167, 246);
            Curve(context, 141, 246, 117, 241, 107, 229);
        });
        private static readonly Geometry StandingCollar = Collar.Clone();

        static BearArt()
        {
            StandingCollar.Transform = new TranslateTransform(0, -9);
            StandingCollar.Freeze();
        }

        internal static void DrawDeskBody(DrawingContext dc, bool bubu, double turn, double lift, double blink,
            double effort = 0, double delight = 0, double? voicedMouth = null)
        {
            dc.PushTransform(new TranslateTransform(DeskShift(turn), lift + DeskBaseLift));
            dc.DrawGeometry(Fur(bubu), Line, FrontBody);
            if (!bubu)
                dc.DrawGeometry(Outline, null, Collar);
            double eyeScale = 1 + .105 * Ease(Math.Abs(turn) / .24);
            DrawHead(dc, bubu, turn, blink, false, effort, delight, eyeScale, voicedMouth);
            dc.Pop();
        }

        internal static void DrawDeskArms(DrawingContext dc, bool bubu, double turn, double lift, Point leftHand, Point rightHand)
        {
            double shift = DeskShift(turn);
            double shoulderY = 252 + DeskBaseLift + lift;
            double leftLean = Math.Min(12, Math.Max(0, leftHand.X - 153) * .23);
            double rightLean = Math.Min(12, Math.Max(0, 198 - rightHand.X) * .23);
            // The filled root overlaps the torso, without a stroked cut across the shoulder.
            DrawArm(dc, bubu, new Point(123 + shift + leftLean, shoulderY), leftHand, false, 14.5, true);
            DrawArm(dc, bubu, new Point(229 + shift - rightLean, shoulderY), rightHand, true, 14.5, true);
        }

        internal static void DrawStanding(
            DrawingContext dc, bool bubu, double centerX, double footY, double scale,
            double facing, double stride, Point? reachTarget, bool happy, double speaking = 0, double headDip = 0)
        {
            double walk = Math.Sin(stride);
            double bounce = Math.Abs(walk) * 2.8;
            double dip = Math.Max(-7, Math.Min(34, headDip));
            dc.PushTransform(new TranslateTransform(centerX - Middle, footY - Sole));
            dc.PushTransform(new ScaleTransform(scale, scale, Middle, Sole));

            var left = new Point(102 + walk * 7, 272 - bounce);
            var right = new Point(250 + walk * 7, 272 - bounce);
            bool leftReaching = false, rightReaching = false;
            if (reachTarget.HasValue)
            {
                Point reach = reachTarget.Value;
                reach = new Point(Middle + (reach.X - centerX) / scale, Sole + (reach.Y - footY) / scale);
                if (reach.X < Middle)
                {
                    left = reach;
                    leftReaching = true;
                }
                else
                {
                    right = reach;
                    rightReaching = true;
                }
            }

            bool leftInFront = leftReaching && left.Y < 232 + dip;
            bool rightInFront = rightReaching && right.Y < 232 + dip;
            Geometry torso = StandingBody(walk, bounce, !leftReaching, !rightReaching);
            dc.DrawGeometry(Fur(bubu), Line, torso);
            if (!bubu)
                DrawSocks(dc, torso, walk);
            Point leftShoulder = new Point(117, 250 - bounce);
            Point rightShoulder = new Point(235, 250 - bounce);
            if (leftReaching && !leftInFront)
                DrawArm(dc, bubu, leftShoulder, left, false, 13.1);
            if (rightReaching && !rightInFront)
                DrawArm(dc, bubu, rightShoulder, right, true, 13.1);
            DrawStandingPawSeams(dc, walk, bounce, !leftReaching, !rightReaching);
            dc.PushTransform(new TranslateTransform(.18 * dip * facing, dip - bounce));
            dc.PushTransform(new RotateTransform(.12 * dip * facing, Middle, 214));
            if (!bubu)
                dc.DrawGeometry(Outline, null, StandingCollar);
            DrawHead(dc, bubu, facing, 0, happy, eyeScale: 1.16, voicedMouth: speaking, standing: true);
            dc.Pop();
            dc.Pop();
            if (leftInFront)
                DrawArm(dc, bubu, leftShoulder, left, false, 13.1);
            if (rightInFront)
                DrawArm(dc, bubu, rightShoulder, right, true, 13.1);
            dc.Pop();
            dc.Pop();
        }

        private static Geometry StandingBody(double walk, double bounce, bool leftRest = false, bool rightRest = false)
        {
            double leftStep = Math.Max(0, walk) * 9;
            double rightStep = Math.Max(0, -walk) * 9;
            double advance = 6 * walk;
            double swing = 3.5 * walk;
            return Path(context =>
            {
                context.BeginFigure(new Point(133, 211 - bounce), true, true);
                Curve(context, 115, 214 - bounce, 105, 228 - bounce, 100, 245 - bounce);
                if (leftRest)
                {
                    Curve(context, 94, 249 - bounce, 88, 260 - bounce + swing, 87, 269 - bounce + swing);
                    Curve(context, 85, 279 - bounce + swing, 96, 284 - bounce + swing, 100, 275 - bounce + swing);
                    Curve(context, 95, 285 - bounce + swing, 95, 296 - bounce, 100, 305 - bounce);
                }
                else
                    Curve(context, 91, 265 - bounce, 90, 288 - bounce, 100, 305 - bounce);
                Curve(context, 104, 315 - bounce, 110 - advance, 323 - leftStep, 119 - advance, 327 - leftStep);
                Curve(context, 131 - advance, 333 - leftStep, 151 - advance, 332 - leftStep, 161 - advance, 319 - leftStep);
                Curve(context, 167, 320, 185, 320, 191 + advance, 319 - rightStep);
                Curve(context, 201 + advance, 332 - rightStep, 221 + advance, 333 - rightStep, 233 + advance, 327 - rightStep);
                Curve(context, 242 + advance, 323 - rightStep, 248, 315 - bounce, 252, 305 - bounce);
                if (rightRest)
                {
                    Curve(context, 257, 296 - bounce, 257, 285 - bounce - swing, 252, 275 - bounce - swing);
                    Curve(context, 256, 284 - bounce - swing, 267, 279 - bounce - swing, 265, 269 - bounce - swing);
                    Curve(context, 264, 260 - bounce - swing, 258, 249 - bounce, 252, 245 - bounce);
                }
                else
                    Curve(context, 262, 288 - bounce, 261, 265 - bounce, 252, 245 - bounce);
                Curve(context, 247, 228 - bounce, 237, 214 - bounce, 219, 211 - bounce);
                Curve(context, 194, 204 - bounce, 158, 204 - bounce, 133, 211 - bounce);
            });
        }

        private static void DrawStandingPawSeams(DrawingContext dc, double walk, double bounce, bool leftRest, bool rightRest)
        {
            double swing = walk * 3.5;
            dc.DrawGeometry(null, Line, Path(context =>
            {
                if (leftRest)
                {
                    context.BeginFigure(new Point(108, 258 - bounce + swing), false, false);
                    Curve(context, 105, 260 - bounce + swing, 103, 271 - bounce + swing, 100, 275 - bounce + swing);
                }
                if (rightRest)
                {
                    context.BeginFigure(new Point(244, 258 - bounce - swing), false, false);
                    Curve(context, 247, 260 - bounce - swing, 249, 271 - bounce - swing, 252, 275 - bounce - swing);
                }
            }));
        }

        private static void DrawSocks(DrawingContext dc, Geometry torso, double walk)
        {
            double advance = 6 * walk;
            double leftStep = Math.Max(0, walk) * 9;
            double rightStep = Math.Max(0, -walk) * 9;
            dc.PushClip(torso);
            dc.DrawEllipse(Outline, null, new Point(133 - advance, 331 - leftStep), 20, 9);
            dc.DrawEllipse(Outline, null, new Point(219 + advance, 331 - rightStep), 20, 9);
            dc.Pop();
        }

        private static Geometry HeadAt(double turn, bool standing = false)
        {
            return Path(context =>
            {
                context.BeginFigure(new Point(Middle, Mix(44.9, 44.6, turn)), true, true);
                for (int i = 0; i < Profile.GetLength(0); i++)
                    context.BezierTo(HeadPoint(i, 0, turn, standing), HeadPoint(i, 2, turn, standing),
                        HeadPoint(i, 4, turn, standing), true, true);
            });
        }

        private static Point HeadPoint(int segment, int axis, double turn, bool standing)
        {
            double x = Mix(FrontCoordinate(segment, axis), Profile[segment, axis], turn);
            double y = Mix(FrontCoordinate(segment, axis + 1), Profile[segment, axis + 1], turn);
            if (standing)
            {
                x = Middle + (x - Middle) * (1 + .06 * Ease((y - 194) / 39));
                y = 44.9 + (y - 44.9) * .947;
            }
            return new Point(x, y);
        }

        private static double FrontCoordinate(int segment, int coordinate)
        {
            const int half = 9;
            if (segment < half)
                return FrontRight[segment, coordinate];
            int source = 2 * half - segment - 1;
            bool mirror = coordinate % 2 == 0;
            double point = coordinate < 4
                ? FrontRight[source, (coordinate + 2) % 4]
                : source == 0
                    ? mirror ? Middle : 44.9
                    : FrontRight[source - 1, coordinate];
            return mirror ? 2 * Middle - point : point;
        }

        private static void DrawHead(DrawingContext dc, bool bubu, double facing, double blink, bool happy,
            double effort = 0, double delight = 0, double eyeScale = 1, double? voicedMouth = null, bool standing = false)
        {
            double turn = Clamp(Math.Abs(facing));
            double joy = happy ? 1 : Clamp(delight);
            effort = Clamp(effort) * (1 - .85 * joy);
            bool flip = facing < 0;
            if (flip)
                dc.PushTransform(new ScaleTransform(-1, 1, Middle, 0));

            double earTurn = Ease((turn - .10) / .90);
            double nearEarX = Mix(93.5, 168.2, earTurn);
            double nearEarY = Mix(68.6, 58.5, earTurn);
            double nearEarWidth = Mix(21.7, 13.7, earTurn);
            double nearEarHeight = Mix(21.5, 20.4, earTurn);
            double profileEar = Ease((turn - .46) / .47);
            DrawEar(dc, bubu, nearEarX, nearEarY, nearEarWidth, nearEarHeight);
            dc.PushOpacity(1 - Ease((turn - .39) / .54));
            DrawEar(dc, bubu, Mix(259.5, 215, earTurn), Mix(68.5, 57, earTurn),
                Mix(21.8, 9, earTurn), Mix(21.6, 13, earTurn));
            dc.Pop();

            Geometry head = turn <= .001 ? (standing ? StandingFrontHead : FrontHead)
                : turn >= .999 ? (standing ? StandingSideHead : SideHead) : HeadAt(turn, standing);
            if (bubu)
            {
                dc.DrawGeometry(Tan, null, head);
                Geometry edge = turn <= .001 ? (standing ? BrownStandingFrontOutline : BrownFrontOutline)
                    : turn >= .999 ? (standing ? BrownStandingSideOutline : BrownSideOutline)
                    : OpenNeck(head, standing ? StandingNeck : FrontBody);
                dc.DrawGeometry(Outline, null, edge);
            }
            else
                dc.DrawGeometry(White, Line, head);
            if (profileEar > 0)
            {
                dc.PushOpacity(profileEar);
                DrawEar(dc, bubu, nearEarX, nearEarY, nearEarWidth, nearEarHeight);
                dc.Pop();
            }

            Brush cheek = bubu ? (standing ? StandingPeach : Peach) : (standing ? StandingPink : Pink);
            Brush eye = bubu ? DarkTan : Outline;
            Pen brow = bubu ? BrownBrowLine : MouthLine;
            // A glance moves the features together. The profile only compresses
            // their spacing once the bear actually turns away from the viewer.
            double profile = Ease((turn - .22) / .78);
            double foreshorten = Ease((turn - .40) / .60);
            double nearEyeFront = standing ? (bubu ? 133.5 : 134.7) : (bubu ? 136.5 : 132.2);
            double farEyeFront = standing ? (bubu ? 218.5 : 217.3) : (bubu ? 215.5 : 219.6);
            double nearEyeX = Mix(nearEyeFront + 61 * turn, 265.0, profile);
            double nearEyeY = Mix(standing ? 170.7 : (bubu ? 166.5 : 167.4), standing ? 169.5 : 167.9, turn);
            double farEyeX = Mix(farEyeFront + 54 * turn, 289.0, profile);
            double farEyeY = nearEyeY - 3 * profile;
            double eyeWidth = (bubu ? 9.9 : 10.1) * (1 + .012 * joy);
            double eyeHeight = Mix(bubu ? 9.9 : 10.0, 10.2, turn) * eyeScale * (1 + .012 * joy - .09 * effort);
            double farDetails = 1 - Ease((turn - .46) / .41);
            double primaryBrow = bubu ? (standing ? .32 : 1) * (1 - .75 * joy) : Ease(effort) * .83;
            double squint = Math.Max(blink, .22 * Ease((delight - .38) / .62));
            double nearCheekFront = standing ? (bubu ? 104 : 102) : (bubu ? 105.6 : 98.3);
            double farCheekFront = standing ? 2 * Middle - nearCheekFront : (bubu ? 247.4 : 253.6);
            double cheekY = standing ? 197.5 : (bubu ? 196.9 : 198.2);
            double cheekHeight = (standing ? 23.3 : 21.1) + .7 * joy;
            double nearCheekWidth = (standing ? 23.7 : (bubu ? 20.5 : 21.2)) + .9 * joy;
            double farCheekWidth = (standing ? 23.7 : 21.2) + .9 * joy;

            dc.PushClip(head);
            dc.DrawEllipse(cheek, null, new Point(Mix(nearCheekFront + 61 * turn, 241.6, profile),
                Mix(cheekY, 199.5, turn)), Mix(nearCheekWidth, 14.5, foreshorten), cheekHeight);
            if (farDetails > 0)
            {
                dc.PushOpacity(farDetails);
                dc.DrawEllipse(cheek, null, new Point(Mix(farCheekFront + 45 * turn, 292, profile), cheekY),
                    Mix(farCheekWidth, 12, foreshorten), cheekHeight);
                DrawEye(dc, eye, brow, new Point(farEyeX, farEyeY), Mix(eyeWidth, 7, foreshorten) * eyeScale,
                    eyeHeight, squint);
                DrawBrow(dc, brow, farEyeX, farEyeY, true, primaryBrow, effort);
                dc.Pop();
            }
            DrawEye(dc, eye, brow, new Point(nearEyeX, nearEyeY), Mix(eyeWidth, 7.2, foreshorten) * eyeScale,
                eyeHeight, squint);
            DrawBrow(dc, brow, nearEyeX, nearEyeY, false, primaryBrow, effort);
            double mouthVisibility = 1 - Ease((turn - .52) / .39);
            if (mouthVisibility > 0)
            {
                dc.PushOpacity(mouthVisibility);
                double opening = voicedMouth.HasValue ? Clamp(voicedMouth.Value) : Ease((joy - .07) / .85);
                DrawMouth(dc, bubu, Mix(176 + 57 * turn, 288, profile),
                    standing ? 175.0 : (bubu ? 172.2 : 171.0), opening, standing);
                dc.Pop();
            }
            dc.Pop();
            if (flip)
                dc.Pop();
        }

        private static Geometry OpenNeck(Geometry head, Geometry torso)
        {
            // Bubu's cheeks meet the shoulders directly. The center of the head
            // outline disappears inside the same colored torso.
            Geometry outline = Geometry.Combine(head.GetWidenedPathGeometry(Line), torso,
                GeometryCombineMode.Exclude, null);
            outline.Freeze();
            return outline;
        }

        private static void DrawEar(DrawingContext dc, bool bubu, double x, double y, double width, double height)
        {
            dc.DrawEllipse(bubu ? EarRim : Outline, Line, new Point(x, y), width, height);
            if (bubu)
                dc.DrawEllipse(EarCore, null, new Point(x, y + 1.1), width - 5.4, height - 5.1);
        }

        private static void DrawEye(DrawingContext dc, Brush fill, Pen line, Point center,
            double width, double height, double blink)
        {
            double closed = Clamp(blink);
            if (closed < .78)
            {
                dc.DrawEllipse(fill, null, center, width, height * (1 - closed));
                return;
            }
            double x = center.X, y = center.Y;
            dc.DrawGeometry(null, line, Path(context =>
            {
                context.BeginFigure(new Point(x - 6.5, y), false, false);
                Curve(context, x - 3, y + 4, x + 3, y + 4, x + 6.5, y);
            }));
        }

        private static void DrawBrow(DrawingContext dc, Pen line, double eyeX, double eyeY, bool right,
            double opacity, double effort)
        {
            if (opacity <= .01)
                return;
            double side = right ? -1 : 1;
            double x = eyeX + side * (5.0 - 2.5 * effort);
            double y = eyeY - 24.0 + 4.0 * effort;
            dc.PushOpacity(opacity);
            dc.DrawLine(line, new Point(x - 4.8 * side, y - 2.0 - 1.5 * effort),
                new Point(x + 4.8 * side, y + 2.0 + 2.5 * effort));
            dc.Pop();
        }

        private static void DrawMouth(DrawingContext dc, bool bubu, double x, double y, double opening, bool standing)
        {
            double width = standing ? (bubu ? 9.4 : 8.8) : (bubu ? 8.8 : 11.2);
            Pen stroke = bubu ? BrownMouthLine : MouthLine;
            bool speaking = opening > .05;
            dc.DrawGeometry(speaking ? MouthInterior : null, stroke, Path(context =>
            {
                context.BeginFigure(new Point(x - width, y), speaking, speaking);
                Curve(context, x - width - .7, y + 6, x - 4, y + 6.5, x, y + 2.3);
                Curve(context, x + 4, y + 6.5, x + width + .7, y + 6, x + width, y);
                if (speaking)
                {
                    double depth = Mix(6, standing ? (bubu ? 16.5 : 21.1) : (bubu ? 17.4 : 22.5), opening);
                    Curve(context, x + width * .99, y + depth * .67, x + width * .63, y + depth, x, y + depth);
                    Curve(context, x - width * .63, y + depth, x - width * .99, y + depth * .67, x - width, y);
                }
            }));
        }

        private static double Mix(double from, double to, double value)
        {
            return from + (to - from) * value;
        }

        private static double Clamp(double value)
        {
            return Math.Max(0, Math.Min(1, value));
        }

        private static double Ease(double value)
        {
            double unit = Clamp(value);
            return unit * unit * (3 - 2 * unit);
        }

        private static void DrawArm(DrawingContext dc, bool bubu, Point shoulder, Point paw, bool right, double radius,
            bool fingertipTarget = false)
        {
            Vector reach = paw - shoulder;
            double distance = reach.Length;
            if (distance < 9)
            {
                reach = new Vector(right ? 6 : -6, 8);
                paw = shoulder + reach;
                distance = reach.Length;
            }

            Vector along = reach / distance;
            Vector across = new Vector(-along.Y, along.X);
            double capDepth = radius * 1.10;
            if (fingertipTarget)
            {
                // The tip of the cap curve, including half the stroke, reaches the target.
                double inset = Math.Min(distance * .65, capDepth * .75 + Line.Thickness / 2);
                paw -= along * inset;
                reach = paw - shoulder;
                distance = reach.Length;
                capDepth = (inset - Line.Thickness / 2) / .75;
            }
            double bend = Math.Min(distance * .18, 14);
            Vector elbow = new Vector(right ? bend : -bend, bend * .45);
            Point upperRoot = shoulder + across * radius;
            Point lowerRoot = shoulder - across * radius;
            Point upperPalm = paw + across * (radius * .83);
            Point lowerPalm = paw - across * (radius * .83);
            Vector cap = along * capDepth;

            Geometry arm = Path(context =>
            {
                context.BeginFigure(upperRoot, true, false);
                context.BezierTo(upperRoot + reach * .31 + elbow, upperPalm - reach * .21 + elbow,
                    upperPalm, true, true);
                context.BezierTo(upperPalm + cap, lowerPalm + cap, lowerPalm, true, true);
                context.BezierTo(lowerPalm - reach * .21 + elbow, lowerRoot + reach * .31 + elbow,
                    lowerRoot, true, true);
            });
            dc.DrawGeometry(Fur(bubu), Line, arm);
        }

        private static double DeskShift(double turn)
        {
            return 8 * turn;
        }

        private static Brush Fur(bool bubu)
        {
            return bubu ? Tan : White;
        }

        private static Geometry Path(Action<StreamGeometryContext> draw)
        {
            var path = new StreamGeometry();
            using (StreamGeometryContext context = path.Open())
                draw(context);
            path.Freeze();
            return path;
        }

        private static void Curve(StreamGeometryContext context, double x1, double y1, double x2, double y2, double x3, double y3)
        {
            context.BezierTo(new Point(x1, y1), new Point(x2, y2), new Point(x3, y3), true, true);
        }

        private static Brush ColorOf(string hex)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }

        private static Pen RoundPen(Brush brush, double thickness)
        {
            var pen = new Pen(brush, thickness)
            {
                LineJoin = PenLineJoin.Round,
                StartLineCap = PenLineCap.Round,
                EndLineCap = PenLineCap.Round
            };
            pen.Freeze();
            return pen;
        }
    }
}
