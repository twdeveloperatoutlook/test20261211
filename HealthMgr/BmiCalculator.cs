namespace HealthMgr
{
    public class BmiCalculator
    {
        public int Weight { get; set; }
        public int Height { get; set; }
        public float BMI
        {
            get
            {
                return Calculate();
            }
        }


        public float Calculate()
        {
            float result = 0;
            float height = Height / 100f;
            result = Weight / (height * height);

            return result;
        }

        public static string GetHealthAdvice(float bmi)
        {
            if (!float.IsFinite(bmi) || bmi <= 0)
                throw new ArgumentOutOfRangeException(nameof(bmi));

            if (bmi < 18.5f)
                return "成人體重過輕：建議均衡飲食，必要時諮詢醫師或營養師。";
            if (bmi < 24f)
                return "成人體重正常：建議維持均衡飲食及規律運動。";
            if (bmi < 27f)
                return "成人體重過重：建議均衡飲食、規律運動並留意體重變化。";
            return "成人肥胖：建議調整飲食及運動習慣，並諮詢醫師或營養師。";
        }
    }
}