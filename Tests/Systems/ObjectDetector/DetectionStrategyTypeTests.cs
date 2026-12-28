using System;
using System.Linq;
using NUnit.Framework;
using WealksPlayground.Systems.ObjectDetector.Runtime.Enums;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Tests {
    public class DetectionStrategyTypeTests {
        [Test]
        public void Values_NameEveryStrategyOfTheModule() {
            var strategies = typeof(IDetectionStrategy).Assembly.GetTypes()
                .Where(type => type.IsClass && !type.IsAbstract && typeof(IDetectionStrategy).IsAssignableFrom(type))
                .Select(type => type.Name.Replace("Strategy", string.Empty));

            Assert.That(Enum.GetNames(typeof(DetectionStrategyType)), Is.SupersetOf(strategies));
        }
    }
}
