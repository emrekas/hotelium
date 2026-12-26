using UnityEngine;

namespace Hotelium.Presentation.UI
{
    /// <summary>
    /// 64x64 anti-aliased white flat vector-style procedural icons drawn via 2D SDF math
    /// and cached as Sprites. Tint cleanly via <see cref="UnityEngine.UI.Image.color"/>.
    /// Coordinate convention inside drawers: (0,0) = bottom-left, (64,64) = top-right.
    /// </summary>
    public static class UiIcons
    {
        private const int Size = 64;

        private static Sprite _cash;
        private static Sprite _star;
        private static Sprite _bed;
        private static Sprite _desk;
        private static Sprite _broom;
        private static Sprite _wrench;
        private static Sprite _coffee;
        private static Sprite _corridor;
        private static Sprite _guest;
        private static Sprite _staff;
        private static Sprite _clock;
        private static Sprite _chart;
        private static Sprite _megaphone;
        private static Sprite _bank;
        private static Sprite _trophy;
        private static Sprite _reviews;
        private static Sprite _save;
        private static Sprite _building;
        private static Sprite _play;
        private static Sprite _pause;
        private static Sprite _fastForward;
        private static Sprite _trash;
        private static Sprite _rotate;
        private static Sprite _door;
        private static Sprite _soundOn;
        private static Sprite _soundOff;
        private static Sprite _warning;
        private static Sprite _autoPlace;
        private static Sprite _expand;
        private static Sprite _eye;
        private static Sprite _check;
        private static Sprite _select;
        private static Sprite _weatherSun;
        private static Sprite _weatherCloud;
        private static Sprite _weatherRain;
        private static Sprite _alertBell;
        private static Sprite _report;
        private static Sprite _undo;
        private static Sprite _redo;
        private static Sprite _blueprint;
        private static Sprite _infoCircle;
        private static Sprite _arrowUp;
        private static Sprite _arrowDown;
        private static Sprite _walls;
        private static Sprite _labels;
        private static Sprite _settings;
        private static Sprite _menu;

        public static Sprite Cash { get { return _cash != null ? _cash : (_cash = BuildCash()); } }
        public static Sprite Coin { get { return Cash; } }
        public static Sprite Star { get { return _star != null ? _star : (_star = BuildStar()); } }
        public static Sprite Bed { get { return _bed != null ? _bed : (_bed = BuildBed()); } }
        public static Sprite Desk { get { return _desk != null ? _desk : (_desk = BuildDesk()); } }
        public static Sprite Broom { get { return _broom != null ? _broom : (_broom = BuildBroom()); } }
        public static Sprite Wrench { get { return _wrench != null ? _wrench : (_wrench = BuildWrench()); } }
        public static Sprite Coffee { get { return _coffee != null ? _coffee : (_coffee = BuildCoffee()); } }
        public static Sprite Corridor { get { return _corridor != null ? _corridor : (_corridor = BuildCorridor()); } }
        public static Sprite Guest { get { return _guest != null ? _guest : (_guest = BuildGuest()); } }
        public static Sprite Staff { get { return _staff != null ? _staff : (_staff = BuildStaff()); } }
        public static Sprite Clock { get { return _clock != null ? _clock : (_clock = BuildClock()); } }
        public static Sprite Chart { get { return _chart != null ? _chart : (_chart = BuildChart()); } }
        public static Sprite Megaphone { get { return _megaphone != null ? _megaphone : (_megaphone = BuildMegaphone()); } }
        public static Sprite Bank { get { return _bank != null ? _bank : (_bank = BuildBank()); } }
        public static Sprite Trophy { get { return _trophy != null ? _trophy : (_trophy = BuildTrophy()); } }
        public static Sprite Reviews { get { return _reviews != null ? _reviews : (_reviews = BuildReviews()); } }
        public static Sprite Save { get { return _save != null ? _save : (_save = BuildSave()); } }
        public static Sprite Building { get { return _building != null ? _building : (_building = BuildBuilding()); } }
        public static Sprite Play { get { return _play != null ? _play : (_play = BuildPlay()); } }
        public static Sprite Pause { get { return _pause != null ? _pause : (_pause = BuildPause()); } }
        public static Sprite FastForward { get { return _fastForward != null ? _fastForward : (_fastForward = BuildFastForward()); } }
        public static Sprite Trash { get { return _trash != null ? _trash : (_trash = BuildTrash()); } }
        public static Sprite Rotate { get { return _rotate != null ? _rotate : (_rotate = BuildRotate()); } }
        public static Sprite Door { get { return _door != null ? _door : (_door = BuildDoor()); } }
        public static Sprite SoundOn { get { return _soundOn != null ? _soundOn : (_soundOn = BuildSoundOn()); } }
        public static Sprite SoundOff { get { return _soundOff != null ? _soundOff : (_soundOff = BuildSoundOff()); } }
        public static Sprite Warning { get { return _warning != null ? _warning : (_warning = BuildWarning()); } }
        public static Sprite AutoPlace { get { return _autoPlace != null ? _autoPlace : (_autoPlace = BuildAutoPlace()); } }
        public static Sprite Expand { get { return _expand != null ? _expand : (_expand = BuildExpand()); } }
        public static Sprite Eye { get { return _eye != null ? _eye : (_eye = BuildEye()); } }
        public static Sprite Check { get { return _check != null ? _check : (_check = BuildCheck()); } }
        public static Sprite Select { get { return _select != null ? _select : (_select = BuildSelect()); } }
        public static Sprite WeatherSun { get { return _weatherSun != null ? _weatherSun : (_weatherSun = BuildWeatherSun()); } }
        public static Sprite WeatherCloud { get { return _weatherCloud != null ? _weatherCloud : (_weatherCloud = BuildWeatherCloud()); } }
        public static Sprite WeatherRain { get { return _weatherRain != null ? _weatherRain : (_weatherRain = BuildWeatherRain()); } }
        public static Sprite AlertBell { get { return _alertBell != null ? _alertBell : (_alertBell = BuildAlertBell()); } }
        public static Sprite Report { get { return _report != null ? _report : (_report = BuildReport()); } }
        public static Sprite Undo { get { return _undo != null ? _undo : (_undo = BuildUndo()); } }
        public static Sprite Redo { get { return _redo != null ? _redo : (_redo = BuildRedo()); } }
        public static Sprite Blueprint { get { return _blueprint != null ? _blueprint : (_blueprint = BuildBlueprint()); } }
        public static Sprite InfoCircle { get { return _infoCircle != null ? _infoCircle : (_infoCircle = BuildInfoCircle()); } }
        public static Sprite ArrowUp { get { return _arrowUp != null ? _arrowUp : (_arrowUp = BuildArrowUp()); } }
        public static Sprite ArrowDown { get { return _arrowDown != null ? _arrowDown : (_arrowDown = BuildArrowDown()); } }
        public static Sprite Walls { get { return _walls != null ? _walls : (_walls = BuildWalls()); } }
        public static Sprite Labels { get { return _labels != null ? _labels : (_labels = BuildLabels()); } }
        public static Sprite Settings { get { return _settings != null ? _settings : (_settings = BuildSettings()); } }
        public static Sprite Menu { get { return _menu != null ? _menu : (_menu = BuildMenu()); } }

        private static Sprite BuildCash()
        {
            var c = new IconCanvas();
            c.FillCircle(32f, 32f, 25f);
            c.CutRing(32f, 32f, 19.5f, 3.0f);
            // Crisp currency glyph ($) carved inside coin.
            c.CutSegment(32f, 18f, 32f, 46f, 2.3f);
            c.CutArc(32f, 36.5f, 6.8f, 45f, 270f, 2.4f);
            c.CutArc(32f, 27.5f, 6.8f, -135f, 90f, 2.4f);
            return c.ToSprite("Cash");
        }

        private static Sprite BuildStar()
        {
            var c = new IconCanvas();
            c.FillStar(32f, 31f, 26f, 11.2f, 5, 1.8f);
            return c.ToSprite("Star");
        }

        private static Sprite BuildBed()
        {
            var c = new IconCanvas();
            // Headboard & footboard legs
            c.FillRoundedRect(7f, 12f, 13f, 46f, 2.5f);
            c.FillRoundedRect(51f, 12f, 57f, 32f, 2.5f);
            // Frame & mattress
            c.FillRoundedRect(9f, 18f, 55f, 29f, 3f);
            // Pillow
            c.FillRoundedRect(15f, 31f, 27f, 39f, 4f);
            // Blanket mound
            c.FillRoundedRect(29f, 27f, 52f, 38f, 4.5f);
            // Subtle crease between pillow & blanket
            c.CutRoundedRect(26.5f, 26f, 29.5f, 41f, 1f);
            return c.ToSprite("Bed");
        }

        private static Sprite BuildDesk()
        {
            var c = new IconCanvas();
            // Reception counter body
            c.FillRoundedRect(8f, 11f, 56f, 27f, 3.5f);
            // Counter lip overhanging slightly
            c.FillRoundedRect(5f, 25f, 59f, 31f, 2.5f);
            // Front inset accent slot
            c.CutRoundedRect(15f, 16f, 49f, 21f, 2f);
            // Service bell on counter
            c.FillHalfCircleTop(32f, 33f, 11.5f);
            c.FillRoundedRect(18f, 31f, 46f, 35.5f, 2f);
            c.FillSegment(32f, 44f, 32f, 49f, 2.5f);
            c.FillRoundedRect(27f, 47.5f, 37f, 51.5f, 2f);
            return c.ToSprite("Desk");
        }

        private static Sprite BuildBroom()
        {
            var c = new IconCanvas();
            // Diagonal handle
            c.FillSegment(47f, 55f, 27f, 29f, 3.2f);
            // Binding collar
            c.FillRotBox(24.5f, 25.5f, 10.5f, 3.8f, 38f * Mathf.Deg2Rad, 2f);
            // Angled bristles head
            c.FillTriangle(17f, 25f, 31f, 15f, 8f, 9f);
            c.FillTriangle(31f, 15f, 22f, 6f, 8f, 9f);
            c.FillRoundedRect(8f, 8f, 10f, 10f, 1f);
            // Carve crisp bristle lines
            c.CutSegment(18f, 20f, 11f, 11f, 1.3f);
            c.CutSegment(23f, 17f, 16.5f, 8.5f, 1.3f);
            return c.ToSprite("Broom");
        }

        private static Sprite BuildWrench()
        {
            var c = new IconCanvas();
            // Handle shaft
            c.FillSegment(14f, 14f, 39f, 39f, 5.2f);
            // Open wrench head
            c.FillCircle(42f, 42f, 13.5f);
            // Cut C-jaw notch facing upper-right
            c.FillRotBox(49f, 49f, 8.5f, 5.5f, 45f * Mathf.Deg2Rad, 2.2f, subtract: true);
            // Small grip hole at handle tail
            c.CutCircle(14.5f, 14.5f, 2.4f);
            return c.ToSprite("Wrench");
        }

        private static Sprite BuildCoffee()
        {
            var c = new IconCanvas();
            // Mug body (rounded bottom, crisp top)
            c.FillRoundedRect(13f, 12f, 43f, 39f, 7f);
            c.FillRoundedRect(13f, 28f, 43f, 39f, 2f);
            // D-handle on right
            c.StrokeCircle(43f, 26f, 9f, 4.4f);
            c.CutRoundedRect(15f, 15f, 40f, 36f, 3f);
            // Restore mug interior cleanly
            c.FillRoundedRect(13f, 12f, 43f, 39f, 7f);
            c.FillRoundedRect(13f, 28f, 43f, 39f, 2f);
            // Saucer base
            c.FillRoundedRect(8f, 7f, 48f, 11.5f, 2.5f);
            // Soft steam wisps above mug
            c.FillSegment(22f, 45f, 24f, 54f, 2.2f);
            c.FillSegment(34f, 45f, 36f, 56f, 2.2f);
            return c.ToSprite("Coffee");
        }

        private static Sprite BuildCorridor()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(9f, 34f, 29f, 54f, 4f);
            c.FillRoundedRect(35f, 34f, 55f, 54f, 4f);
            c.FillRoundedRect(9f, 9f, 29f, 29f, 4f);
            c.FillRoundedRect(35f, 9f, 55f, 29f, 4f);
            return c.ToSprite("Corridor");
        }

        private static Sprite BuildGuest()
        {
            var c = new IconCanvas();
            // Head
            c.FillCircle(32f, 43f, 11f);
            // Shoulders dome
            c.FillHalfCircleTop(32f, 11f, 20f);
            c.FillRoundedRect(12f, 9f, 52f, 15f, 4f);
            return c.ToSprite("Guest");
        }

        private static Sprite BuildStaff()
        {
            var c = new IconCanvas();
            // Primary person
            c.FillCircle(25f, 42f, 9.5f);
            c.FillHalfCircleTop(25f, 12f, 16.5f);
            c.FillRoundedRect(8.5f, 10f, 41.5f, 16f, 3.5f);
            // Secondary smaller person behind on right
            c.FillCircle(44f, 40f, 7.5f);
            c.FillHalfCircleTop(44f, 15f, 12f);
            c.FillRoundedRect(36f, 13f, 56f, 18f, 3f);
            // Subtle separator cut so foreground person reads clearly
            c.CutArc(25f, 12f, 19f, 20f, 90f, 1.5f);
            return c.ToSprite("Staff");
        }

        private static Sprite BuildClock()
        {
            var c = new IconCanvas();
            c.StrokeCircle(32f, 32f, 24.5f, 5.2f);
            // Clock hands (pointing ~10:15 / 12:15)
            c.FillSegment(32f, 32f, 32f, 46.5f, 3.2f);
            c.FillSegment(32f, 32f, 43f, 25f, 3.0f);
            c.FillCircle(32f, 32f, 3.8f);
            return c.ToSprite("Clock");
        }

        private static Sprite BuildChart()
        {
            var c = new IconCanvas();
            // Baseline
            c.FillRoundedRect(8f, 9f, 56f, 14f, 2.5f);
            // 3 ascending bars
            c.FillRoundedRect(12f, 17f, 23f, 33f, 2.5f);
            c.FillRoundedRect(26.5f, 17f, 37.5f, 44f, 2.5f);
            c.FillRoundedRect(41f, 17f, 52f, 55f, 2.5f);
            return c.ToSprite("Chart");
        }

        private static Sprite BuildMegaphone()
        {
            var c = new IconCanvas();
            // Cone pointing upper-right
            c.FillTriangle(10f, 26f, 42f, 51f, 42f, 13f);
            c.FillRoundedRect(8f, 22f, 18f, 36f, 3.5f);
            // Bell lip
            c.FillRoundedRect(39f, 12f, 45f, 52f, 3f);
            // Handle
            c.FillSegment(19f, 23f, 24f, 9f, 4f);
            // Sound wave arcs
            c.FillArc(43f, 32f, 10f, -45f, 45f, 2.4f);
            c.FillArc(43f, 32f, 16f, -42f, 42f, 2.2f);
            return c.ToSprite("Megaphone");
        }

        private static Sprite BuildBank()
        {
            var c = new IconCanvas();
            // Roof pediment
            c.FillTriangle(7f, 41f, 57f, 41f, 32f, 56f);
            c.FillRoundedRect(9f, 38f, 55f, 43f, 2f);
            // 3 pillars
            c.FillRoundedRect(13f, 18f, 21f, 38f, 2f);
            c.FillRoundedRect(28f, 18f, 36f, 38f, 2f);
            c.FillRoundedRect(43f, 18f, 51f, 38f, 2f);
            // Base steps
            c.FillRoundedRect(8f, 12f, 56f, 18f, 2f);
            c.FillRoundedRect(6f, 7f, 58f, 12f, 2f);
            return c.ToSprite("Bank");
        }

        private static Sprite BuildTrophy()
        {
            var c = new IconCanvas();
            // Cup body
            c.FillRoundedRect(17f, 27f, 47f, 54f, 9f);
            c.FillRoundedRect(17f, 42f, 47f, 54f, 2.5f);
            // Left & right handles
            c.StrokeCircle(17f, 43f, 7.5f, 3.6f);
            c.StrokeCircle(47f, 43f, 7.5f, 3.6f);
            // Restore cup cleanly over handle inner edges
            c.FillRoundedRect(17f, 27f, 47f, 54f, 9f);
            c.FillRoundedRect(17f, 42f, 47f, 54f, 2.5f);
            // Stem & base
            c.FillRoundedRect(28f, 16f, 36f, 29f, 2f);
            c.FillRoundedRect(18f, 9f, 46f, 17f, 3f);
            return c.ToSprite("Trophy");
        }

        private static Sprite BuildReviews()
        {
            var c = new IconCanvas();
            // Speech bubble
            c.FillRoundedRect(7f, 19f, 57f, 55f, 9f);
            c.FillTriangle(17f, 22f, 30f, 22f, 13f, 8f);
            // Cut crisp 5-point star inside bubble
            c.CutStar(32f, 37.5f, 12.5f, 5.4f, 5, 0.8f);
            return c.ToSprite("Reviews");
        }

        private static Sprite BuildSave()
        {
            var c = new IconCanvas();
            // Floppy outer body
            c.FillRoundedRect(9f, 9f, 55f, 55f, 5f);
            // Diagonal cut on top-right corner
            c.FillTriangle(46f, 57f, 57f, 57f, 57f, 46f, subtract: true);
            // Top metal shutter cutout
            c.CutRoundedRect(18f, 38f, 42f, 54f, 2.5f);
            // Restore little slider bar in shutter
            c.FillRoundedRect(34f, 41f, 39f, 51f, 1.5f);
            // Bottom label area cutout
            c.CutRoundedRect(17f, 12f, 47f, 29f, 2.5f);
            return c.ToSprite("Save");
        }

        private static Sprite BuildBuilding()
        {
            var c = new IconCanvas();
            // Tall main hotel tower + short wing
            c.FillRoundedRect(13f, 8f, 51f, 56f, 3.5f);
            // Cutout windows (2 columns x 3 rows)
            for (int row = 0; row < 3; row++)
            {
                float y0 = 26f + row * 10f;
                c.CutRoundedRect(20f, y0, 28f, y0 + 6.5f, 1.5f);
                c.CutRoundedRect(36f, y0, 44f, y0 + 6.5f, 1.5f);
            }
            // Front entrance doorway
            c.CutRoundedRect(27f, 8f, 37f, 20f, 2f);
            return c.ToSprite("Building");
        }

        private static Sprite BuildPlay()
        {
            var c = new IconCanvas();
            c.FillRoundedTriangle(19f, 11f, 19f, 53f, 52f, 32f, 3.2f);
            return c.ToSprite("Play");
        }

        private static Sprite BuildPause()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(14f, 11f, 26.5f, 53f, 4f);
            c.FillRoundedRect(37.5f, 11f, 50f, 53f, 4f);
            return c.ToSprite("Pause");
        }

        private static Sprite BuildFastForward()
        {
            var c = new IconCanvas();
            c.FillRoundedTriangle(8f, 13f, 8f, 51f, 33f, 32f, 2.4f);
            c.FillRoundedTriangle(31f, 13f, 31f, 51f, 56f, 32f, 2.4f);
            return c.ToSprite("FastForward");
        }

        private static Sprite BuildTrash()
        {
            var c = new IconCanvas();
            // Lid bar + top handle
            c.FillRoundedRect(11f, 44f, 53f, 50f, 2.8f);
            c.FillRoundedRect(24f, 49f, 40f, 55.5f, 2.8f);
            // Tapered bin body
            c.FillRoundedRect(16f, 9f, 48f, 41f, 4.5f);
            // Slats cutout
            c.CutRoundedRect(23f, 15f, 27.5f, 35f, 1.8f);
            c.CutRoundedRect(36.5f, 15f, 41f, 35f, 1.8f);
            return c.ToSprite("Trash");
        }

        private static Sprite BuildRotate()
        {
            var c = new IconCanvas();
            // 270 deg circular arc
            c.FillArc(32f, 32f, 21f, 45f, 320f, 4.6f);
            // Arrowhead at end of arc (pointing upward-right near top)
            c.FillRoundedTriangle(41f, 55f, 55f, 47f, 41f, 39f, 1.4f);
            return c.ToSprite("Rotate");
        }

        private static Sprite BuildDoor()
        {
            var c = new IconCanvas();
            // Outer door frame
            c.FillRoundedRect(14f, 8f, 50f, 56f, 4f);
            // Door inner recessed panel cutout
            c.CutRoundedRect(21f, 15f, 43f, 49f, 2f);
            // Re-fill leaf slightly smaller for strong silhouette
            c.FillRoundedRect(23f, 10f, 41f, 48f, 1.5f);
            // Doorknob cutout
            c.CutCircle(36.5f, 30f, 2.6f);
            return c.ToSprite("Door");
        }

        private static Sprite BuildSoundOn()
        {
            var c = new IconCanvas();
            // Speaker body + cone
            c.FillRoundedRect(9f, 23f, 21f, 41f, 3f);
            c.FillTriangle(17f, 25f, 17f, 39f, 34f, 51f);
            c.FillTriangle(17f, 25f, 34f, 51f, 34f, 13f);
            // Sound wave arcs
            c.FillArc(34f, 32f, 11f, -48f, 48f, 2.9f);
            c.FillArc(34f, 32f, 19.5f, -46f, 46f, 2.8f);
            return c.ToSprite("SoundOn");
        }

        private static Sprite BuildSoundOff()
        {
            var c = new IconCanvas();
            // Speaker body + cone
            c.FillRoundedRect(9f, 23f, 21f, 41f, 3f);
            c.FillTriangle(17f, 25f, 17f, 39f, 34f, 51f);
            c.FillTriangle(17f, 25f, 34f, 51f, 34f, 13f);
            // Mute X on right
            c.FillSegment(41f, 24f, 55f, 40f, 3.0f);
            c.FillSegment(41f, 40f, 55f, 24f, 3.0f);
            return c.ToSprite("SoundOff");
        }

        private static Sprite BuildWarning()
        {
            var c = new IconCanvas();
            c.FillRoundedTriangle(7f, 11f, 57f, 11f, 32f, 54f, 4.2f);
            // Cut exclamation mark
            c.CutSegment(32f, 24f, 32f, 41f, 3.0f);
            c.CutCircle(32f, 17.5f, 2.8f);
            return c.ToSprite("Warning");
        }

        private static Sprite BuildAutoPlace()
        {
            var c = new IconCanvas();
            // Large 4-point sparkle
            c.FillStar(30f, 30f, 23f, 6.2f, 4, 0.8f);
            // Secondary companion sparkle upper-right
            c.FillStar(48f, 47f, 10.5f, 3.0f, 4, 0.4f);
            return c.ToSprite("AutoPlace");
        }

        private static Sprite BuildExpand()
        {
            var c = new IconCanvas();
            // 4 diagonal outward arrows
            c.FillSegment(11f, 11f, 24f, 24f, 3.0f);
            c.FillSegment(11f, 11f, 22f, 11f, 2.8f);
            c.FillSegment(11f, 11f, 11f, 22f, 2.8f);

            c.FillSegment(53f, 53f, 40f, 40f, 3.0f);
            c.FillSegment(53f, 53f, 42f, 53f, 2.8f);
            c.FillSegment(53f, 53f, 53f, 42f, 2.8f);

            c.FillSegment(53f, 11f, 40f, 24f, 3.0f);
            c.FillSegment(53f, 11f, 42f, 11f, 2.8f);
            c.FillSegment(53f, 11f, 53f, 22f, 2.8f);

            c.FillSegment(11f, 53f, 24f, 40f, 3.0f);
            c.FillSegment(11f, 53f, 22f, 53f, 2.8f);
            c.FillSegment(11f, 53f, 11f, 42f, 2.8f);
            return c.ToSprite("Expand");
        }

        private static Sprite BuildEye()
        {
            var c = new IconCanvas();
            // Eye almond silhouette via intersection of two large circles
            c.FillLens(32f, 32f, 32f, 17f);
            // Cut iris ring & keep bright pupil dot inside
            c.CutCircle(32f, 32f, 11.2f);
            c.FillCircle(32f, 32f, 5.8f);
            return c.ToSprite("Eye");
        }

        private static Sprite BuildCheck()
        {
            var c = new IconCanvas();
            c.FillSegment(12f, 31f, 26f, 17f, 5.4f);
            c.FillSegment(26f, 17f, 52f, 47f, 5.4f);
            return c.ToSprite("Check");
        }

        private static Sprite BuildSelect()
        {
            var c = new IconCanvas();
            // Crisp pointer arrow
            c.FillRoundedTriangle(16f, 55f, 16f, 15f, 49f, 27f, 2.2f);
            c.FillSegment(28f, 29f, 39f, 10f, 4.4f);
            return c.ToSprite("Select");
        }

        private static Sprite BuildWeatherSun()
        {
            var c = new IconCanvas();
            c.FillCircle(32f, 32f, 13f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 0.25f;
                c.FillSegment(32f + Mathf.Cos(a) * 19f, 32f + Mathf.Sin(a) * 19f, 32f + Mathf.Cos(a) * 26f, 32f + Mathf.Sin(a) * 26f, 2.5f);
            }
            return c.ToSprite("WeatherSun");
        }

        private static Sprite BuildWeatherCloud()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(12f, 16f, 52f, 32f, 8f);
            c.FillCircle(23f, 33f, 11f);
            c.FillCircle(36f, 38f, 13f);
            c.FillCircle(46f, 30f, 9f);
            return c.ToSprite("WeatherCloud");
        }

        private static Sprite BuildWeatherRain()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(12f, 26f, 52f, 40f, 7f);
            c.FillCircle(24f, 41f, 10f);
            c.FillCircle(37f, 45f, 11.5f);
            c.FillCircle(46f, 38f, 8f);
            c.FillSegment(22f, 21f, 17f, 10f, 2.3f);
            c.FillSegment(34f, 21f, 29f, 10f, 2.3f);
            c.FillSegment(46f, 21f, 41f, 10f, 2.3f);
            return c.ToSprite("WeatherRain");
        }

        private static Sprite BuildAlertBell()
        {
            var c = new IconCanvas();
            c.FillHalfCircleTop(32f, 31f, 17f);
            c.FillRoundedRect(15f, 20f, 49f, 34f, 4f);
            c.FillRoundedRect(10f, 16f, 54f, 23f, 3f);
            c.FillCircle(32f, 11f, 5.5f);
            c.FillCircle(32f, 50f, 4.2f);
            return c.ToSprite("AlertBell");
        }

        private static Sprite BuildReport()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(13f, 8f, 51f, 56f, 4.5f);
            c.CutRoundedRect(20f, 42f, 44f, 47f, 1.8f);
            c.CutRoundedRect(20f, 32f, 44f, 36.5f, 1.5f);
            c.CutRoundedRect(20f, 22f, 36f, 26.5f, 1.5f);
            c.CutRoundedRect(20f, 13f, 30f, 17f, 1.5f);
            return c.ToSprite("Report");
        }

        private static Sprite BuildUndo()
        {
            var c = new IconCanvas();
            c.FillArc(35f, 28f, 18f, -30f, 145f, 4.2f);
            c.FillRoundedTriangle(10f, 34f, 27f, 48f, 27f, 24f, 1.8f);
            return c.ToSprite("Undo");
        }

        private static Sprite BuildRedo()
        {
            var c = new IconCanvas();
            c.FillArc(29f, 28f, 18f, 35f, 210f, 4.2f);
            c.FillRoundedTriangle(54f, 34f, 37f, 48f, 37f, 24f, 1.8f);
            return c.ToSprite("Redo");
        }

        private static Sprite BuildBlueprint()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(10f, 10f, 54f, 54f, 4f);
            c.CutRoundedRect(16f, 16f, 48f, 48f, 2f);
            c.FillRoundedRect(14f, 31f, 50f, 34.5f, 1f);
            c.FillRoundedRect(30.5f, 14f, 34f, 50f, 1f);
            return c.ToSprite("Blueprint");
        }

        private static Sprite BuildInfoCircle()
        {
            var c = new IconCanvas();
            c.FillCircle(32f, 32f, 25f);
            c.CutCircle(32f, 44f, 3.6f);
            c.CutRoundedRect(28.5f, 16f, 35.5f, 36f, 2.5f);
            return c.ToSprite("InfoCircle");
        }

        private static Sprite BuildArrowUp()
        {
            var c = new IconCanvas();
            c.FillRoundedTriangle(10f, 14f, 54f, 14f, 32f, 52f, 3.2f);
            return c.ToSprite("ArrowUp");
        }

        private static Sprite BuildArrowDown()
        {
            var c = new IconCanvas();
            c.FillRoundedTriangle(10f, 50f, 54f, 50f, 32f, 12f, 3.2f);
            return c.ToSprite("ArrowDown");
        }

        private static Sprite BuildWalls()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(8f, 10f, 56f, 23f, 2f);
            c.FillRoundedRect(8f, 26f, 30f, 39f, 2f);
            c.FillRoundedRect(34f, 26f, 56f, 39f, 2f);
            c.FillRoundedRect(8f, 42f, 56f, 54f, 2f);
            return c.ToSprite("Walls");
        }

        private static Sprite BuildLabels()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(9f, 20f, 46f, 44f, 4f);
            c.FillRoundedTriangle(42f, 44f, 42f, 20f, 57f, 32f, 2.2f);
            c.CutCircle(44f, 32f, 3.6f);
            return c.ToSprite("Labels");
        }

        private static Sprite BuildSettings()
        {
            var c = new IconCanvas();
            c.FillCircle(32f, 32f, 18.5f);
            for (int i = 0; i < 8; i++)
            {
                float angleRad = i * Mathf.PI * 0.25f;
                float tx = 32f + Mathf.Cos(angleRad) * 21.5f;
                float ty = 32f + Mathf.Sin(angleRad) * 21.5f;
                c.FillRotBox(tx, ty, 5.2f, 4.4f, angleRad, 1.4f);
            }
            c.CutCircle(32f, 32f, 8.2f);
            return c.ToSprite("Settings");
        }

        private static Sprite BuildMenu()
        {
            var c = new IconCanvas();
            c.FillRoundedRect(11f, 43f, 53f, 50f, 3.5f);
            c.FillRoundedRect(11f, 28.5f, 53f, 35.5f, 3.5f);
            c.FillRoundedRect(11f, 14f, 53f, 21f, 3.5f);
            return c.ToSprite("Menu");
        }

        private sealed class IconCanvas
        {
            private readonly float[] _alpha = new float[Size * Size];

            public void FillCircle(float cx, float cy, float r)
            {
                BlendSdf(r, (x, y) => Dist(x, y, cx, cy) - r, subtract: false);
            }

            public void CutCircle(float cx, float cy, float r)
            {
                BlendSdf(r, (x, y) => Dist(x, y, cx, cy) - r, subtract: true);
            }

            public void StrokeCircle(float cx, float cy, float r, float thickness)
            {
                float halfT = thickness * 0.5f;
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float d = Mathf.Abs(Dist(x + 0.5f, y + 0.5f, cx, cy) - r) - halfT;
                        Add(x, y, Cov(d));
                    }
                }
            }

            public void CutRing(float cx, float cy, float r, float thickness)
            {
                float halfT = thickness * 0.5f;
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float d = Mathf.Abs(Dist(x + 0.5f, y + 0.5f, cx, cy) - r) - halfT;
                        Sub(x, y, Cov(d));
                    }
                }
            }

            public void FillHalfCircleTop(float cx, float cy, float r)
            {
                for (int y = 0; y < Size; y++)
                {
                    float py = y + 0.5f;
                    for (int x = 0; x < Size; x++)
                    {
                        float px = x + 0.5f;
                        float dc = Dist(px, py, cx, cy) - r;
                        float d = Mathf.Max(dc, cy - py);
                        Add(x, y, Cov(d));
                    }
                }
            }

            public void FillRoundedRect(float x0, float y0, float x1, float y1, float r)
            {
                float cx = (x0 + x1) * 0.5f;
                float cy = (y0 + y1) * 0.5f;
                float hw = Mathf.Max(0f, (x1 - x0) * 0.5f - r);
                float hh = Mathf.Max(0f, (y1 - y0) * 0.5f - r);
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float d = SdRoundedBox(x + 0.5f - cx, y + 0.5f - cy, hw, hh, r);
                        Add(x, y, Cov(d));
                    }
                }
            }

            public void CutRoundedRect(float x0, float y0, float x1, float y1, float r)
            {
                float cx = (x0 + x1) * 0.5f;
                float cy = (y0 + y1) * 0.5f;
                float hw = Mathf.Max(0f, (x1 - x0) * 0.5f - r);
                float hh = Mathf.Max(0f, (y1 - y0) * 0.5f - r);
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float d = SdRoundedBox(x + 0.5f - cx, y + 0.5f - cy, hw, hh, r);
                        Sub(x, y, Cov(d));
                    }
                }
            }

            public void FillRotBox(float cx, float cy, float halfW, float halfH, float angleRad, float r, bool subtract = false)
            {
                float ca = Mathf.Cos(-angleRad);
                float sa = Mathf.Sin(-angleRad);
                float hw = Mathf.Max(0f, halfW - r);
                float hh = Mathf.Max(0f, halfH - r);
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = x + 0.5f - cx;
                        float dy = y + 0.5f - cy;
                        float rx = dx * ca - dy * sa;
                        float ry = dx * sa + dy * ca;
                        float d = SdRoundedBox(rx, ry, hw, hh, r);
                        if (subtract) Sub(x, y, Cov(d));
                        else Add(x, y, Cov(d));
                    }
                }
            }

            public void FillSegment(float ax, float ay, float bx, float by, float r)
            {
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float d = SdSegment(x + 0.5f, y + 0.5f, ax, ay, bx, by) - r;
                        Add(x, y, Cov(d));
                    }
                }
            }

            public void CutSegment(float ax, float ay, float bx, float by, float r)
            {
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float d = SdSegment(x + 0.5f, y + 0.5f, ax, ay, bx, by) - r;
                        Sub(x, y, Cov(d));
                    }
                }
            }

            public void FillTriangle(float ax, float ay, float bx, float by, float cx, float cy, bool subtract = false)
            {
                FillRoundedTriangle(ax, ay, bx, by, cx, cy, 0f, subtract);
            }

            public void FillRoundedTriangle(float ax, float ay, float bx, float by, float cx, float cy, float r, bool subtract = false)
            {
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float d = SdTriangle(x + 0.5f, y + 0.5f, ax, ay, bx, by, cx, cy) - r;
                        if (subtract) Sub(x, y, Cov(d));
                        else Add(x, y, Cov(d));
                    }
                }
            }

            public void FillArc(float cx, float cy, float r, float startDeg, float endDeg, float halfThick)
            {
                SampleArc(cx, cy, r, startDeg, endDeg, halfThick, subtract: false);
            }

            public void CutArc(float cx, float cy, float r, float startDeg, float endDeg, float halfThick)
            {
                SampleArc(cx, cy, r, startDeg, endDeg, halfThick, subtract: true);
            }

            private void SampleArc(float cx, float cy, float r, float startDeg, float endDeg, float halfThick, bool subtract)
            {
                int steps = Mathf.Max(8, Mathf.CeilToInt(Mathf.Abs(endDeg - startDeg) / 10f));
                float prevX = cx + Mathf.Cos(startDeg * Mathf.Deg2Rad) * r;
                float prevY = cy + Mathf.Sin(startDeg * Mathf.Deg2Rad) * r;
                for (int i = 1; i <= steps; i++)
                {
                    float t = (float)i / steps;
                    float ang = Mathf.Lerp(startDeg, endDeg, t) * Mathf.Deg2Rad;
                    float nx = cx + Mathf.Cos(ang) * r;
                    float ny = cy + Mathf.Sin(ang) * r;
                    if (subtract) CutSegment(prevX, prevY, nx, ny, halfThick);
                    else FillSegment(prevX, prevY, nx, ny, halfThick);
                    prevX = nx;
                    prevY = ny;
                }
            }

            public void FillStar(float cx, float cy, float outerR, float innerR, int points, float roundR)
            {
                SampleStar(cx, cy, outerR, innerR, points, roundR, subtract: false);
            }

            public void CutStar(float cx, float cy, float outerR, float innerR, int points, float roundR)
            {
                SampleStar(cx, cy, outerR, innerR, points, roundR, subtract: true);
            }

            private void SampleStar(float cx, float cy, float outerR, float innerR, int points, float roundR, bool subtract)
            {
                int count = points * 2;
                float[] vx = new float[count];
                float[] vy = new float[count];
                float start = Mathf.PI * 0.5f;
                for (int i = 0; i < count; i++)
                {
                    float a = start + i * Mathf.PI / points;
                    float rad = (i % 2 == 0) ? outerR : innerR;
                    vx[i] = cx + Mathf.Cos(a) * rad;
                    vy[i] = cy + Mathf.Sin(a) * rad;
                }

                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float px = x + 0.5f;
                        float py = y + 0.5f;
                        float d = SdPolygon(px, py, vx, vy, count) - roundR;
                        if (subtract) Sub(x, y, Cov(d));
                        else Add(x, y, Cov(d));
                    }
                }
            }

            public void FillLens(float cx, float cy, float halfW, float halfH)
            {
                // Radius of circle passing through (cx - halfW, cy), (cx + halfW, cy), (cx, cy + halfH)
                float r = (halfW * halfW + halfH * halfH) / (2f * halfH);
                float offY = r - halfH;
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float px = x + 0.5f;
                        float py = y + 0.5f;
                        float d1 = Dist(px, py, cx, cy - offY) - r;
                        float d2 = Dist(px, py, cx, cy + offY) - r;
                        Add(x, y, Cov(Mathf.Max(d1, d2)));
                    }
                }
            }

            public Sprite ToSprite(string iconName)
            {
                var pixels = new Color32[Size * Size];
                for (int i = 0; i < pixels.Length; i++)
                {
                    byte a = (byte)Mathf.Clamp(Mathf.RoundToInt(_alpha[i] * 255f), 0, 255);
                    pixels[i] = new Color32(255, 255, 255, a);
                }

                var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
                {
                    name = "Hotelium_Icon_" + iconName,
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                tex.SetPixels32(pixels);
                tex.Apply(false, true);

                return Sprite.Create(tex, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            }

            private void BlendSdf(float unused, System.Func<float, float, float> sdf, bool subtract)
            {
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float c = Cov(sdf(x + 0.5f, y + 0.5f));
                        if (subtract) Sub(x, y, c);
                        else Add(x, y, c);
                    }
                }
            }

            private void Add(int x, int y, float c)
            {
                int idx = y * Size + x;
                if (c > _alpha[idx]) _alpha[idx] = c;
            }

            private void Sub(int x, int y, float c)
            {
                int idx = y * Size + x;
                float keep = 1f - c;
                if (keep < _alpha[idx]) _alpha[idx] = _alpha[idx] * keep;
            }

            private static float Cov(float sd)
            {
                return Mathf.Clamp01(0.5f - sd * 0.85f);
            }

            private static float Dist(float ax, float ay, float bx, float by)
            {
                float dx = ax - bx;
                float dy = ay - by;
                return Mathf.Sqrt(dx * dx + dy * dy);
            }

            private static float SdRoundedBox(float px, float py, float halfW, float halfH, float r)
            {
                float qx = Mathf.Abs(px) - halfW;
                float qy = Mathf.Abs(py) - halfH;
                float ox = Mathf.Max(qx, 0f);
                float oy = Mathf.Max(qy, 0f);
                return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
            }

            private static float SdSegment(float px, float py, float ax, float ay, float bx, float by)
            {
                float pax = px - ax;
                float pay = py - ay;
                float bax = bx - ax;
                float bay = by - ay;
                float denom = bax * bax + bay * bay;
                float h = denom > 0.0001f ? Mathf.Clamp01((pax * bax + pay * bay) / denom) : 0f;
                float dx = pax - bax * h;
                float dy = pay - bay * h;
                return Mathf.Sqrt(dx * dx + dy * dy);
            }

            private static float SdTriangle(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
            {
                float e0x = bx - ax, e0y = by - ay;
                float e1x = cx - bx, e1y = cy - by;
                float e2x = ax - cx, e2y = ay - cy;

                float v0x = px - ax, v0y = py - ay;
                float v1x = px - bx, v1y = py - by;
                float v2x = px - cx, v2y = py - cy;

                float p0 = Mathf.Clamp01((v0x * e0x + v0y * e0y) / Mathf.Max(0.0001f, e0x * e0x + e0y * e0y));
                float p1 = Mathf.Clamp01((v1x * e1x + v1y * e1y) / Mathf.Max(0.0001f, e1x * e1x + e1y * e1y));
                float p2 = Mathf.Clamp01((v2x * e2x + v2y * e2y) / Mathf.Max(0.0001f, e2x * e2x + e2y * e2y));

                float pq0x = v0x - e0x * p0, pq0y = v0y - e0y * p0;
                float pq1x = v1x - e1x * p1, pq1y = v1y - e1y * p1;
                float pq2x = v2x - e2x * p2, pq2y = v2y - e2y * p2;

                float s = Mathf.Sign(e0x * e2y - e0y * e2x);
                float d0 = pq0x * pq0x + pq0y * pq0y;
                float s0 = s * (v0x * e0y - v0y * e0x);
                float d1 = pq1x * pq1x + pq1y * pq1y;
                float s1 = s * (v1x * e1y - v1y * e1x);
                float d2 = pq2x * pq2x + pq2y * pq2y;
                float s2 = s * (v2x * e2y - v2y * e2x);

                float d = Mathf.Min(d0, Mathf.Min(d1, d2));
                float sign = Mathf.Min(s0, Mathf.Min(s1, s2));
                return -Mathf.Sqrt(d) * Mathf.Sign(sign);
            }

            private static float SdPolygon(float px, float py, float[] vx, float[] vy, int count)
            {
                float d = (px - vx[0]) * (px - vx[0]) + (py - vy[0]) * (py - vy[0]);
                float s = 1f;
                for (int i = 0, j = count - 1; i < count; j = i, i++)
                {
                    float ex = vx[j] - vx[i];
                    float ey = vy[j] - vy[i];
                    float wx = px - vx[i];
                    float wy = py - vy[i];
                    float denom = Mathf.Max(0.0001f, ex * ex + ey * ey);
                    float h = Mathf.Clamp01((wx * ex + wy * ey) / denom);
                    float bx = wx - ex * h;
                    float by = wy - ey * h;
                    float cand = bx * bx + by * by;
                    if (cand < d) d = cand;

                    bool c1 = py >= vy[i];
                    bool c2 = py < vy[j];
                    bool c3 = ex * wy > ey * wx;
                    if ((c1 && c2 && c3) || (!c1 && !c2 && !c3))
                    {
                        s = -s;
                    }
                }

                return s * Mathf.Sqrt(d);
            }
        }
    }
}
