using _Project.Develop.Runtime.Utils.Reactive;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Score
{
    public class ScoreSystem 
    {
        private ReactiveVariable<int> _score;

        public ScoreSystem(ReactiveVariable<int> score)
        {
            _score = score;
        }

        public IReadOnlyVariable<int> Score => _score;

        public void Add(int score)
        {
            if (score <= 0)
                throw new System.ArgumentException();

            _score.Value += score;
        }
    }
}
