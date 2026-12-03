using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace AmberScreen.Feedback.Tests
{
    public class FeedbackTests
    {
        readonly List<GameObject> m_Objects = new List<GameObject>();
        Action<float, float> m_Motors;

        [SetUp]
        public void SetUp()
        {
            m_Motors = FeedbackHooks.SetMotors;
            FeedbackAccess.ResetForTests();
            FeedbackAccess.IsPaused = () => false;
            FeedbackTime.ResetForTests();
            FeedbackTicker.ResetForTests();
            Time.timeScale = 1f;
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < m_Objects.Count; i++)
            {
                if (m_Objects[i] != null)
                    UnityEngine.Object.DestroyImmediate(m_Objects[i]);
            }

            m_Objects.Clear();
            FeedbackHooks.SetMotors = m_Motors;
            FeedbackAccess.ResetForTests();
            FeedbackTime.ResetForTests();
            FeedbackTicker.ResetForTests();
            Time.timeScale = 1f;
        }

        [Test]
        public void PlayIntensity_ScalesShakeAmplitude()
        {
            var target = New("ShakeTarget").transform;
            var player = Player("Shake");
            player.feedbacks.Add(Shake(target, 2f));

            player.Play(1f);
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.AreEqual(2f, target.localPosition.x, 0.001f);

            player.Play(0.5f);
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.AreEqual(1f, target.localPosition.x, 0.001f);
        }

        [Test]
        public void IntensityZero_PlaysNothing()
        {
            var target = New("ZeroTarget").transform;
            var player = Player("Zero");
            player.feedbacks.Add(Shake(target, 2f));

            player.Play(0f);
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.IsFalse(player.IsPlaying);
            Assert.AreEqual(0f, target.localPosition.x, 0.0001f);

            player.intensity = 0f;
            player.Play(1f);
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.IsFalse(player.IsPlaying);
            Assert.AreEqual(0f, target.localPosition.x, 0.0001f);

            player.intensity = 1f;
            var quiet = Shake(target, 2f);
            quiet.intensity = 0f;
            player.feedbacks.Clear();
            player.feedbacks.Add(quiet);
            player.Play(1f);
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.IsFalse(player.IsPlaying);
            Assert.AreEqual(0f, target.localPosition.x, 0.0001f);
        }

        [Test]
        public void ClockFactors_MultiplyThenRestoreSlowMotion()
        {
            Time.timeScale = 2f;
            FeedbackTime.Clock.SetGameScale(2f);

            var slow = Player("Slow");
            slow.feedbacks.Add(new TimeScaleRampFeedback
            {
                targetScale = 0.3f,
                easeIn = 0f,
                hold = 5f,
                easeOut = 0f,
                duration = 5f
            });
            var hit = Player("Hit");
            hit.feedbacks.Add(new HitStopFeedback { duration = 1f });

            slow.Play(1f);
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.AreEqual(0.3f, FeedbackTime.Clock.FeedbackFactor, 0.02f);
            Assert.AreEqual(0.6f, Time.timeScale, 0.02f);

            hit.Play(1f);
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.AreEqual(0f, FeedbackTime.Clock.FeedbackFactor, 0.001f);
            Assert.AreEqual(0f, Time.timeScale, 0.001f);

            hit.Stop();
            Assert.AreEqual(0.3f, FeedbackTime.Clock.FeedbackFactor, 0.02f);
            Assert.AreEqual(0.6f, Time.timeScale, 0.02f);

            slow.Stop();
            Assert.AreEqual(1f, FeedbackTime.Clock.FeedbackFactor, 0.001f);
            Assert.AreEqual(2f, Time.timeScale, 0.001f);
        }

        [Test]
        public void PausedClock_DoesNotWriteTimeScale()
        {
            Time.timeScale = 0.4f;
            FeedbackAccess.IsPaused = () => true;
            FeedbackTime.Clock.SetFactor(FeedbackTime.RentId(), 0f);
            FeedbackTime.Clock.Apply();
            Assert.AreEqual(0.4f, Time.timeScale, 0.0001f);
        }

        [Test]
        public void Stop_ClearsRumbleAndFactors()
        {
            float low = -1f;
            float high = -1f;
            FeedbackHooks.SetMotors = (l, h) =>
            {
                low = l;
                high = h;
            };

            Time.timeScale = 1f;
            FeedbackTime.Clock.SetGameScale(1f);
            var player = Player("Stop");
            player.feedbacks.Add(new TimeScaleRampFeedback
            {
                targetScale = 0.25f,
                easeIn = 0f,
                hold = 4f,
                easeOut = 0f,
                duration = 4f
            });
            player.feedbacks.Add(new RumbleFeedback { duration = 1f });

            player.Play(1f);
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.AreEqual(0.25f, FeedbackTime.Clock.FeedbackFactor, 0.02f);
            Assert.Greater(low, 0.5f);
            Assert.Greater(FeedbackAccess.LastRumbleLow, 0.5f);

            player.Stop();
            Assert.AreEqual(1f, FeedbackTime.Clock.FeedbackFactor, 0.001f);
            Assert.AreEqual(1f, Time.timeScale, 0.001f);
            Assert.AreEqual(0f, low, 0.0001f);
            Assert.AreEqual(0f, high, 0.0001f);
            Assert.AreEqual(0f, FeedbackAccess.LastRumbleLow, 0.0001f);
            Assert.AreEqual(0f, FeedbackAccess.LastRumbleHigh, 0.0001f);
        }

        [Test]
        public void CooldownAndChance_GatePlayback()
        {
            float now = 0f;
            FeedbackAccess.NowUnscaled = () => now;
            var player = Player("Cooldown");
            var probe = new ProbeFeedback();
            player.feedbacks.Add(probe);
            player.cooldown = 5f;

            player.Play();
            Assert.IsTrue(player.IsPlaying);
            player.Stop();
            player.Play();
            Assert.IsFalse(player.IsPlaying);
            now = 5f;
            player.Play();
            Assert.IsTrue(player.IsPlaying);
            player.Stop();

            var gated = Player("EntryCooldown");
            var gatedProbe = new ProbeFeedback { cooldown = 5f };
            gated.feedbacks.Add(gatedProbe);
            now = 10f;
            gated.Play();
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.AreEqual(1, gatedProbe.plays);
            gated.Stop();
            gated.Play();
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.AreEqual(1, gatedProbe.plays);
            now = 15f;
            gated.Play();
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.AreEqual(2, gatedProbe.plays);
            gated.Stop();

            var chance = Player("Chance");
            var missed = new ProbeFeedback { chance = 0f };
            chance.feedbacks.Add(missed);
            FeedbackAccess.Random01 = () => 0f;
            chance.Play();
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.AreEqual(0, missed.plays);

            FeedbackAccess.Random01 = () => 0.9f;
            chance.chance = 10f;
            chance.feedbacks.Clear();
            chance.feedbacks.Add(new ProbeFeedback());
            chance.Play();
            Assert.IsFalse(chance.IsPlaying);

            FeedbackAccess.Random01 = () => 0f;
            chance.chance = 100f;
            chance.Play();
            Assert.IsTrue(chance.IsPlaying);
        }

        [Test]
        public void Pause_BlocksScaledAndLetsUnscaledTick()
        {
            FeedbackAccess.IsPaused = () => true;
            var player = Player("Paused");
            var scaled = new ProbeFeedback();
            var unscaled = new ProbeFeedback { unscaled = true };
            player.feedbacks.Add(scaled);
            player.feedbacks.Add(unscaled);

            player.Play();
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.IsFalse(scaled.played);
            Assert.AreEqual(0, scaled.ticks);
            Assert.IsTrue(unscaled.played);
            Assert.Greater(unscaled.ticks, 0);
            player.Stop();

            FeedbackAccess.IsPaused = () => false;
            var later = Player("PauseLater");
            var scaledLater = new ProbeFeedback();
            var unscaledLater = new ProbeFeedback { unscaled = true };
            later.feedbacks.Add(scaledLater);
            later.feedbacks.Add(unscaledLater);
            later.Play();
            FeedbackTicker.Tick(0.1f, 0.1f);
            int scaledTicks = scaledLater.ticks;
            int unscaledTicks = unscaledLater.ticks;
            Assert.Greater(scaledTicks, 0);

            FeedbackAccess.IsPaused = () => true;
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.AreEqual(scaledTicks, scaledLater.ticks);
            Assert.Greater(unscaledLater.ticks, unscaledTicks);
        }

        [Test]
        public void ReduceStrength_ScalesShakeAndFlash()
        {
            var target = New("ReduceShake").transform;
            var shake = Player("ReduceShakePlayer");
            shake.feedbacks.Add(Shake(target, 2f));
            FeedbackAccess.ReduceScreenShake = true;
            shake.Play(1f);
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.AreEqual(0.5f, target.localPosition.x, 0.001f);

            shake.Stop();
            FeedbackAccess.ReducedShakeStrength = 0.5f;
            shake.Play(1f);
            FeedbackTicker.Tick(0.1f, 0.1f);
            Assert.AreEqual(1f, target.localPosition.x, 0.001f);

            var flashGo = New("Flash");
            var image = flashGo.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0f);
            float weight = 0f;
            var previousGet = FeedbackHooks.GetVolumeWeight;
            var previousSet = FeedbackHooks.SetVolumeWeight;
            FeedbackHooks.GetVolumeWeight = _ => 0f;
            FeedbackHooks.SetVolumeWeight = (_, value) => weight = value;
            var flash = Player("ReduceFlashPlayer");
            flash.feedbacks.Add(new ScreenFlashFeedback
            {
                image = image,
                volume = image,
                duration = 1f,
                peakAlpha = 1f,
                colour = Color.white,
                alphaCurve = AnimationCurve.Constant(0f, 1f, 1f)
            });
            try
            {
                FeedbackAccess.ReduceFlashes = true;
                flash.Play(1f);
                FeedbackTicker.Tick(0.05f, 0.05f);
                Assert.AreEqual(0.25f, image.color.a, 0.001f);
                Assert.AreEqual(0.25f, weight, 0.001f);

                flash.Stop();
                FeedbackAccess.ReducedFlashStrength = 0.4f;
                flash.Play(1f);
                FeedbackTicker.Tick(0.05f, 0.05f);
                Assert.AreEqual(0.4f, image.color.a, 0.001f);
                Assert.AreEqual(0.4f, weight, 0.001f);

                flash.Stop();
                FeedbackAccess.ReduceFlashes = false;
                flash.Play(1f);
                FeedbackTicker.Tick(0.05f, 0.05f);
                Assert.AreEqual(1f, image.color.a, 0.001f);
            }
            finally
            {
                FeedbackHooks.GetVolumeWeight = previousGet;
                FeedbackHooks.SetVolumeWeight = previousSet;
            }
        }

        [Test]
        public void ReduceFlashes_StretchesShortFlashToMinimum()
        {
            var flashGo = New("ShortFlash");
            var image = flashGo.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0f);
            var flash = Player("ShortFlashPlayer");
            flash.feedbacks.Add(new ScreenFlashFeedback
            {
                image = image,
                duration = 0.1f,
                peakAlpha = 1f,
                colour = Color.white,
                alphaCurve = AnimationCurve.Constant(0f, 1f, 1f)
            });

            FeedbackAccess.ReduceFlashes = true;
            flash.Play(1f);
            FeedbackTicker.Tick(0.2f, 0.2f);
            Assert.IsTrue(flash.IsPlaying);
            Assert.AreEqual(0.25f, image.color.a, 0.001f);

            FeedbackTicker.Tick(0.15f, 0.15f);
            Assert.IsFalse(flash.IsPlaying);
            Assert.AreEqual(0f, image.color.a, 0.001f);

            FeedbackAccess.ReduceFlashes = false;
            flash.Play(1f);
            FeedbackTicker.Tick(0.15f, 0.15f);
            Assert.IsFalse(flash.IsPlaying);
        }

        [Test]
        public void OverlappingRumbles_KeepTheLouderMotor()
        {
            float low = -1f;
            float high = -1f;
            FeedbackHooks.SetMotors = (l, h) =>
            {
                low = l;
                high = h;
            };

            var strong = Player("RumbleStrong");
            strong.feedbacks.Add(new RumbleFeedback
            {
                duration = 1f,
                lowCurve = AnimationCurve.Constant(0f, 1f, 1f),
                highCurve = AnimationCurve.Constant(0f, 1f, 0.2f)
            });
            var other = Player("RumbleOther");
            other.feedbacks.Add(new RumbleFeedback
            {
                duration = 1f,
                lowCurve = AnimationCurve.Constant(0f, 1f, 0.4f),
                highCurve = AnimationCurve.Constant(0f, 1f, 0.8f)
            });

            strong.Play(1f);
            other.Play(1f);
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.AreEqual(1f, low, 0.001f);
            Assert.AreEqual(0.8f, high, 0.001f);

            strong.Stop();
            Assert.AreEqual(0.4f, low, 0.001f);
            Assert.AreEqual(0.8f, high, 0.001f);

            other.Stop();
            Assert.AreEqual(0f, low, 0.0001f);
            Assert.AreEqual(0f, high, 0.0001f);
        }

        [Test]
        public void Springs_RestoreStartValues()
        {
            var host = New("SpringHost");
            var visual = New("SpringVisual");
            visual.transform.SetParent(host.transform, false);
            visual.transform.localPosition = new Vector3(1f, 2f, 3f);
            visual.transform.localScale = new Vector3(1f, 1f, 1f);

            var player = host.AddComponent<FeedbackPlayer>();
            player.feedbacks.Add(new PunchFeedback
            {
                target = visual.transform,
                duration = 3f,
                punchPosition = true,
                punchScale = true,
                positionStrength = new Vector3(0.5f, 0f, 0f),
                scaleStrength = new Vector3(0.4f, 0.2f, 0f),
                frequency = 5f,
                damping = 0.35f
            });

            player.Play(1f);
            FeedbackTicker.Tick(0.05f, 0.05f);
            Assert.Greater(Mathf.Abs(visual.transform.localPosition.x - 1f), 0.005f);
            player.Stop();
            Assert.AreEqual(1f, visual.transform.localPosition.x, 0.0001f);
            Assert.AreEqual(2f, visual.transform.localPosition.y, 0.0001f);
            Assert.AreEqual(3f, visual.transform.localPosition.z, 0.0001f);
            Assert.AreEqual(1f, visual.transform.localScale.x, 0.0001f);
            Assert.AreEqual(1f, visual.transform.localScale.y, 0.0001f);

            player.Play(1f);
            for (int i = 0; i < 200; i++)
                FeedbackTicker.Tick(0.02f, 0.02f);
            Assert.AreEqual(1f, visual.transform.localPosition.x, 0.02f);
            Assert.AreEqual(1f, visual.transform.localScale.x, 0.02f);
            player.Stop();
            Assert.AreEqual(1f, visual.transform.localPosition.x, 0.0001f);
            Assert.AreEqual(1f, visual.transform.localScale.x, 0.0001f);

            var canvas = New("Canvas");
            canvas.AddComponent<Canvas>();
            var rectGo = New("Rect");
            rectGo.transform.SetParent(canvas.transform, false);
            var rect = rectGo.AddComponent<RectTransform>();
            rect.anchoredPosition = new Vector2(3f, 4f);
            rect.localScale = Vector3.one;
            var ui = canvas.AddComponent<FeedbackPlayer>();
            ui.feedbacks.Add(new PunchFeedback
            {
                target = rect,
                duration = 1f,
                punchPosition = true,
                punchScale = false,
                positionStrength = new Vector3(30f, 0f, 0f),
                frequency = 6f,
                damping = 0.4f
            });
            ui.Play(1f);
            FeedbackTicker.Tick(0.05f, 0.05f);
            ui.Stop();
            Assert.AreEqual(3f, rect.anchoredPosition.x, 0.0001f);
            Assert.AreEqual(4f, rect.anchoredPosition.y, 0.0001f);
        }

        GameObject New(string name)
        {
            var go = new GameObject(name);
            m_Objects.Add(go);
            return go;
        }

        FeedbackPlayer Player(string name)
        {
            var player = New(name).AddComponent<FeedbackPlayer>();
            player.intensity = 1f;
            player.chance = 100f;
            player.durationMultiplier = 1f;
            return player;
        }

        static CameraShakeFeedback Shake(Transform target, float amplitude)
        {
            return new CameraShakeFeedback
            {
                target = target,
                duration = 1f,
                amplitude = amplitude,
                frequency = 0f,
                direction = Vector3.right
            };
        }

        sealed class ProbeFeedback : Feedback
        {
            public int plays;
            public int ticks;
            public bool played;

            protected override void OnPlay(float scale, float effectDuration)
            {
                played = true;
                plays++;
            }

            protected override bool OnTick(float scaledDt, float unscaledDt, float scale)
            {
                ticks++;
                return ticks < 30;
            }
        }
    }
}
