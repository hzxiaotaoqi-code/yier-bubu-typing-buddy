using System;
using System.IO;
using System.Media;
using System.Threading;
using System.Windows;
using System.Windows.Media;

namespace BearDesk
{
    internal sealed class CompanionScenes
    {
        internal const double HandoffDuration = 4.95;
        internal const double WaterDuration = 5.95;
        private const double FirstPat = 1.76;
        private const double SecondPat = 2.68;
        private const double StandingSize = .565;
        private const double StandingFloor = 252;
        private static readonly SolidColorBrush Chestnut = Brush(90, 57, 49);
        private static readonly SolidColorBrush CupBody = Brush(242, 252, 243);
        private static readonly SolidColorBrush CupWater = Brush(145, 220, 217);
        private static readonly SolidColorBrush Rim = Brush(105, 175, 169);
        private static readonly SolidColorBrush Petal = Brush(233, 136, 142);
        private static readonly SolidColorBrush White = Brush(255, 255, 253);
        private static readonly SolidColorBrush Ground = Brush(85, 63, 63, 43);
        private static readonly Pen CupPen = Stroke(Chestnut, 2.2);
        private static readonly Pen RimPen = Stroke(Rim, 1.5);
        private static readonly Pen ShinePen = Stroke(White, 1.5);
        private static readonly Point LeftRest = new Point(122, 267);
        private static readonly Point RightRest = new Point(221, 267);
        private static readonly Lazy<byte[]> Cue = new Lazy<byte[]>(BuildCue);

        private enum Scene { None, Handoff, Water }
        private Scene scene;
        private double startedAt;
        private bool fromBubu, toBubu, cuePending;

        internal bool Active(double now)
        {
            return scene != Scene.None && now - startedAt <
                (scene == Scene.Handoff ? HandoffDuration : WaterDuration);
        }

        internal void StartHandoff(double now, bool fromBubu, bool toBubu, bool playSound)
        {
            scene = Scene.Handoff;
            startedAt = now;
            this.fromBubu = fromBubu;
            this.toBubu = toBubu;
            cuePending = playSound;
        }

        internal void StartWater(double now, bool workerBubu)
        {
            scene = Scene.Water;
            startedAt = now;
            fromBubu = workerBubu;
            toBubu = !workerBubu;
            cuePending = false;
        }

        internal void Reset()
        {
            scene = Scene.None;
            cuePending = false;
        }

        internal bool Draw(DrawingContext dc, double now)
        {
            if (!Active(now)) return false;
            double age = Math.Max(0, now - startedAt);
            if (scene == Scene.Handoff)
                DrawHandoff(dc, age);
            else
                DrawWater(dc, age);
            return true;
        }

        private void DrawHandoff(DrawingContext dc, double age)
        {
            double stepOut = Ease(age, .10, .98);
            double arrive = Ease(age, .10, 1.22);
            double depart = Ease(age, 3.12, 4.77);
            double moveToDesk = Ease(age, 3.38, 4.51);
            double settle = Ease(age, 4.05, HandoffDuration - .02);
            double oldDip = Ease(age, 1.04, 1.52) * (1 - Ease(age, 1.91, 2.20));
            double newDip = Ease(age, 2.15, 2.53) * (1 - Ease(age, 2.87, 3.19));
            double patOld = Ease(age, 1.59, FirstPat) * (1 - Ease(age, FirstPat, 1.94));
            double patNew = Ease(age, 2.52, SecondPat) * (1 - Ease(age, SecondPat, 2.86));
            double together = Math.Max(oldDip, newDip);
            double newcomerX = Mix(-74, 110, arrive) + 8 * together + 66 * moveToDesk;
            double incumbentX = Mix(176, 246, stepOut) - 7 * together + 176 * depart;
            double incumbentFloor = Mix(317, StandingFloor, stepOut);
            double newcomerFloor = Mix(StandingFloor, 314, settle);
            double incumbentNod = 13 * oldDip + 4 * patOld;
            double newcomerNod = 13 * newDip + 4 * patNew;
            double newcomerStride = Walk(age, .10, 1.22) + Walk(age, 3.38, 4.52);
            double incumbentStride = Walk(age, .20, 1.07) + Walk(age, 3.12, 4.76);
            double newcomerFacing = .30 * (1 - Ease(age, 3.74, 4.48));
            double incumbentFacing = -.29 * stepOut + 1.02 * Ease(age, 3.06, 3.36);
            double oldSeated = 1 - Ease(age, .08, .34);
            double newSeated = Ease(age, 4.61, HandoffDuration - .01);

            double newLift = Ease(age, 1.17, 1.59) * (1 - Ease(age, 1.94, 2.18));
            double oldLift = Ease(age, 2.28, 2.53) * (1 - Ease(age, 2.85, 3.11));
            Point? newcomerPaw = PatPaw(newcomerX, newcomerFloor, incumbentX, incumbentFloor, incumbentNod, 1,
                newLift, patOld);
            Point? incumbentPaw = PatPaw(incumbentX, incumbentFloor, newcomerX, newcomerFloor, newcomerNod, -1,
                oldLift, patNew);
            bool happy = age >= 1.10;
            double incumbentSize = Mix(.88, StandingSize, stepOut);
            double newcomerSpeech = .84 * WindowWave(age, 1.19, 1.58) + WindowWave(age, 2.88, 3.28);
            double incumbentSpeech = .86 * WindowWave(age, 1.94, 2.34);
            // The reaching arm is in front of its partner during each pat.
            if (oldLift == 0)
                DrawActor(dc, fromBubu, incumbentX, incumbentFloor, incumbentSize, incumbentFacing,
                    incumbentStride, null, happy, 1 - oldSeated, incumbentSpeech, incumbentNod);
            DrawActor(dc, toBubu, newcomerX, newcomerFloor, Mix(StandingSize, .94, settle),
                newcomerFacing, newcomerStride, newcomerPaw, happy, 1 - newSeated, newcomerSpeech, newcomerNod);
            if (oldLift > 0)
                DrawActor(dc, fromBubu, incumbentX, incumbentFloor, incumbentSize, incumbentFacing,
                    incumbentStride, incumbentPaw, happy, 1 - oldSeated, incumbentSpeech, incumbentNod);
            DrawSeatedBody(dc, fromBubu, oldSeated);
            DrawSeatedBody(dc, toBubu, newSeated);
            DrawFurniture(dc);
            DrawSeatedArms(dc, fromBubu, oldSeated);
            DrawSeatedArms(dc, toBubu, newSeated);

            DrawPatHeart(dc, age - FirstPat, new Point(182, 116), 1);
            DrawPatHeart(dc, age - SecondPat, new Point(171, 116), -1);
            if (cuePending && age >= FirstPat)
            {
                cuePending = false;
                QueueCue();
            }
        }

        private static Point? PatPaw(double giverX, double giverFloor, double partnerX, double partnerFloor,
            double partnerNod, int side, double lift, double touch)
        {
            if (lift <= 0) return null;
            Point rest = new Point(giverX + 42 * side, giverFloor - 28);
            Point temple = new Point(partnerX - (114 - 7 * touch) * StandingSize * side,
                partnerFloor - (194 - partnerNod) * StandingSize - 7 * (1 - touch));
            Point hand = Mix(rest, temple, lift);
            hand.X += 17 * side * lift * (1 - lift);
            return hand;
        }

        private static void DrawPatHeart(DrawingContext dc, double age, Point at, int direction)
        {
            double affection = Ease(age, 0, .16) * (1 - Ease(age, .39, .77));
            if (affection <= 0) return;
            double rise = Ease(age, 0, .77);
            DrawHeart(dc, at + new Vector(7 * direction * rise, -30 * rise), 11.5, affection);
        }

        private void DrawWater(DrawingContext dc, double age)
        {
            double leaveSeat = Ease(age, .06, .70);
            double returnToSeat = Ease(age, 4.64, WaterDuration - .02);
            double carryIn = Ease(age, .30, 1.39);
            double carryOut = Ease(age, 4.51, 5.63);
            double holdOut = Ease(age, 1.43, 2.11);
            double liftCup = Ease(age, 2.18, 2.70);
            double lowerCup = Ease(age, 3.62, 4.11);
            double returnCup = Ease(age, 4.08, 4.49);
            double sip = liftCup * (1 - lowerCup);
            double gulp = WindowWave(age, 2.81, 3.47);
            double workerX = Mix(Mix(176, 109, leaveSeat), 176, returnToSeat);
            double helperX = Mix(Mix(402, 244, carryIn), 407, carryOut);
            double workerFloor = Mix(Mix(318, StandingFloor, leaveSeat), 318, returnToSeat);
            double size = Mix(Mix(.90, StandingSize, leaveSeat), .93, returnToSeat);
            double workerFacing = .52 * leaveSeat * (1 - returnToSeat) * (1 - .65 * sip);
            double helperFacing = -.52 + 1.26 * Ease(age, 4.49, 4.73);

            Point providerGrip = new Point(helperX - 42, StandingFloor - 34 + 2.2 * Math.Sin(Walk(age, .30, 1.39)));
            Point sharedGrip = new Point(176, StandingFloor - 49);
            Point nearMouth = new Point(workerX + 57 * workerFacing * size + 5.4,
                workerFloor - 151 * size + 10.9 + gulp * 1.1);
            Point cup = Mix(Mix(providerGrip, sharedGrip, holdOut), nearMouth, liftCup);
            cup = Mix(Mix(cup, sharedGrip, lowerCup), providerGrip, returnCup);
            double workerGrip = Ease(age, 1.63, 2.09) * (1 - Ease(age, 4.18, 4.49));
            double helperGrip = Math.Max(1 - Ease(age, 2.13, 2.46), Ease(age, 3.75, 4.10));
            Point? workerPaw = workerGrip > 0
                ? (Point?)Mix(new Point(workerX + 42, workerFloor - 28), cup + new Vector(-4, 6), workerGrip) : null;
            Point? helperPaw = helperGrip > 0
                ? (Point?)Mix(new Point(helperX - 42, StandingFloor - 28), cup + new Vector(5, 5), helperGrip) : null;

            double seated = Math.Max(1 - Ease(age, .06, .36), Ease(age, 5.52, WaterDuration - .01));
            DrawActor(dc, toBubu, helperX, StandingFloor, StandingSize, helperFacing,
                Walk(age, .30, 1.39) + Walk(age, 4.51, 5.63), helperPaw, true, 1, .83 * WindowWave(age, 1.46, 1.91));
            DrawActor(dc, fromBubu, workerX, workerFloor, size, workerFacing,
                Walk(age, .24, .72) + Walk(age, 4.83, 5.64), workerPaw, age >= 2.57, 1 - seated,
                .78 * WindowWave(age, 3.92, 4.36));
            DrawSeatedBody(dc, fromBubu, seated);
            DrawFurniture(dc);
            DrawSeatedArms(dc, fromBubu, seated);

            if (cup.X < 366)
                DrawCup(dc, cup, sip * (-23 - 5 * gulp), 1 - .82 * Ease(age, 2.85, 3.66));
            double gratitude = Ease(age, 3.88, 4.16) * (1 - Ease(age, 4.43, 4.95));
            if (gratitude > 0)
                DrawHeart(dc, new Point(177, 151 - 18 * Ease(age, 3.88, 4.95)), 9.5, gratitude);
        }

        private static void DrawActor(DrawingContext dc, bool bubu, double center, double floor, double scale,
            double facing, double stride, Point? target, bool joyful, double opacity, double speaking, double nod = 0)
        {
            if (opacity <= 0 || center < -74 || center > 421) return;
            dc.PushOpacity(opacity);
            double ground = 1 - Ease(floor, StandingFloor + 2, StandingFloor + 12);
            if (ground > 0)
            {
                dc.PushOpacity(ground);
                dc.DrawEllipse(Ground, null, new Point(center, floor + 1.1), 78 * scale, 8.5 * scale);
                dc.Pop();
            }
            BearArt.DrawStanding(dc, bubu, center, floor, scale, facing, stride, target, joyful, speaking, nod);
            dc.Pop();
        }

        private static void DrawSeatedBody(DrawingContext dc, bool bubu, double opacity)
        {
            if (opacity <= 0) return;
            dc.PushOpacity(opacity);
            BearArt.DrawDeskBody(dc, bubu, 0, 0, 0);
            dc.Pop();
        }

        private static void DrawSeatedArms(DrawingContext dc, bool bubu, double opacity)
        {
            if (opacity <= 0) return;
            dc.PushOpacity(opacity);
            BearArt.DrawDeskArms(dc, bubu, 0, 0, LeftRest, RightRest);
            dc.Pop();
        }

        private static void DrawFurniture(DrawingContext dc)
        {
            DeskArt.DrawDesk(dc);
            DeskArt.DrawKeyboard(dc, 0, 0, 0, 0, false);
            DeskArt.DrawMouse(dc, DeskArt.MousePosition(0, 0), 0, 0, 0, 0, 0);
        }

        private static void DrawCup(DrawingContext dc, Point at, double angle, double fill)
        {
            dc.PushTransform(new TranslateTransform(at.X, at.Y));
            dc.PushTransform(new RotateTransform(angle));
            var cup = new StreamGeometry();
            using (StreamGeometryContext shape = cup.Open())
            {
                shape.BeginFigure(new Point(-12, -12), true, true);
                shape.BezierTo(new Point(-11, -2), new Point(-10, 6), new Point(-8, 13), true, true);
                shape.BezierTo(new Point(-5, 16), new Point(5, 16), new Point(8, 13), true, true);
                shape.BezierTo(new Point(10, 6), new Point(11, -2), new Point(12, -12), true, true);
                shape.QuadraticBezierTo(new Point(0, -18), new Point(-12, -12), true, true);
            }
            dc.DrawGeometry(CupBody, CupPen, cup);
            dc.PushClip(cup);
            double waterTop = Mix(9, -6, fill);
            var water = new StreamGeometry();
            using (StreamGeometryContext shape = water.Open())
            {
                shape.BeginFigure(new Point(-14, waterTop), true, true);
                shape.BezierTo(new Point(-6, waterTop - 3), new Point(6, waterTop + 3), new Point(14, waterTop - 1.3), true, true);
                shape.LineTo(new Point(14, 17), true, true);
                shape.LineTo(new Point(-14, 17), true, true);
            }
            dc.DrawGeometry(CupWater, null, water);
            dc.DrawLine(ShinePen, new Point(-7.8, -6), new Point(-6.2, 6));
            dc.Pop();
            dc.DrawEllipse(CupBody, CupPen, new Point(0, -12), 12.1, 3.45);
            var highlight = new StreamGeometry();
            using (StreamGeometryContext shape = highlight.Open())
            {
                shape.BeginFigure(new Point(-7, -11.4), false, false);
                shape.QuadraticBezierTo(new Point(0, -9.5), new Point(5.7, -10.8), true, true);
            }
            dc.DrawGeometry(null, RimPen, highlight);
            dc.Pop();
            dc.Pop();
        }

        private static void DrawHeart(DrawingContext dc, Point at, double size, double opacity)
        {
            var mark = new StreamGeometry();
            using (StreamGeometryContext shape = mark.Open())
            {
                shape.BeginFigure(at + new Vector(0, size), true, true);
                shape.BezierTo(at + new Vector(-1.25 * size, size * .05), at + new Vector(-size, -size),
                    at + new Vector(0, -.37 * size), true, true);
                shape.BezierTo(at + new Vector(size, -size), at + new Vector(1.25 * size, size * .05),
                    at + new Vector(0, size), true, true);
            }
            dc.PushOpacity(opacity);
            dc.DrawGeometry(Petal, null, mark);
            dc.Pop();
        }

        private static double Ease(double time, double start, double end)
        {
            double x = Math.Max(0, Math.Min(1, (time - start) / (end - start)));
            return x * x * (3 - 2 * x);
        }

        private static double Walk(double time, double start, double end)
        {
            double travel = Ease(time, start, end);
            return 4 * Math.PI * travel;
        }

        private static double WindowWave(double time, double start, double finish)
        {
            if (time < start || time > finish) return 0;
            return Math.Pow(Math.Sin(2 * Math.PI * (time - start) / (finish - start)), 2);
        }

        private static double Mix(double from, double to, double amount)
        {
            return from + (to - from) * amount;
        }

        private static Point Mix(Point from, Point to, double amount)
        {
            return from + (to - from) * amount;
        }

        private static SolidColorBrush Brush(byte r, byte g, byte b, byte alpha = 255)
        {
            var brush = new SolidColorBrush(Color.FromArgb(alpha, r, g, b));
            brush.Freeze();
            return brush;
        }

        private static Pen Stroke(Brush brush, double width)
        {
            var pen = new Pen(brush, width) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
            pen.Freeze();
            return pen;
        }

        private static void QueueCue()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    using (var stream = new MemoryStream(Cue.Value, false))
                    using (var sound = new SoundPlayer(stream))
                        sound.PlaySync();
                }
                catch (InvalidOperationException) { }
                catch (TimeoutException) { }
            });
        }

        private static byte[] BuildCue()
        {
            const int rate = 22050;
            const int samples = 30870;
            const double second = SecondPat - FirstPat;
            using (var stream = new MemoryStream())
            using (var wave = new BinaryWriter(stream))
            {
                wave.Write(0x46464952); // RIFF
                wave.Write(36 + 2 * samples);
                wave.Write(0x45564157); // WAVE
                wave.Write(0x20746d66); // fmt 
                wave.Write(16);
                wave.Write((short)1);
                wave.Write((short)1);
                wave.Write(rate);
                wave.Write(rate * 2);
                wave.Write((short)2);
                wave.Write((short)16);
                wave.Write(0x61746164); // data
                wave.Write(2 * samples);
                for (int sample = 0; sample < samples; sample++)
                {
                    double time = (double)sample / rate;
                    double notes = Chime(time, .025, .37, 523.25)
                        + .82 * Chime(time, second + .018, .43, 659.25);
                    double pat = .16 * (Chime(time, 0, .085, 170) + Chime(time, second, .085, 170));
                    wave.Write((short)Math.Round((notes + pat) * 3900));
                }
                wave.Flush();
                return stream.ToArray();
            }
        }

        private static double Chime(double time, double start, double length, double pitch)
        {
            double age = time - start;
            if (age < 0 || age > length) return 0;
            double phase = 2 * Math.PI * pitch * age;
            double envelope = Ease(age, 0, .028) * (1 - Ease(age, length * .65, length))
                * Math.Exp(-4.7 * age / length);
            return envelope * (.90 * Math.Sin(phase) + .10 * Math.Sin(2 * phase) * Math.Exp(-8 * age / length));
        }
    }
}
