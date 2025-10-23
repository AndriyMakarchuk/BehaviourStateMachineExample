using Assets.Scripts.StateMachine;
using Assets.Scripts.StateMachine.Transitions;
using UnityEngine;

namespace Assets.Scripts.EnemyBehaviour
{
    public class EnemieBehaviour : AbstractMonoBehaviourStateMachine
    {
        [SerializeField] private Transform _player;
        [SerializeField] private float _atackPreparationDelay = 1f;
        [SerializeField] private float _atackCooldown = 2f;
        [SerializeField] private float _damage = 10f;
        [SerializeField] private float _atackStartRange = 1f;
        [SerializeField] private float _atackRange = 2f;
        [SerializeField] private float _startChassingRange = 5f;
        [SerializeField] private float _stopChassingRange = 7f;
        private float _health = 100f;

        private Trigger<bool> _stunTrigger = new Trigger<bool>(false);

        protected void Awake()
        {
            AtackData atackData = new AtackData()
            {
                Damage = _damage,
                Range = _atackRange
            };

            IState idleState = new IdleState();
            IState chassingPlayer = new ChasingPlayer(_player);

            IState endAtack = new EndAtack(idleState, _atackCooldown);
            IState atack = new Atack(endAtack, atackData);
            IState prepareAtack = new PrepareAtack(atack, _atackPreparationDelay);

            IState stunned = new Stunned(idleState, 3f);

            IState dead = new Dead();

            AddState(idleState);
            AddState(chassingPlayer);

            AddState(prepareAtack);
            AddState(atack);
            AddState(endAtack);

            AddState(stunned);

            AddState(dead);


            AnyState.AddTransition(new FunctionalTransition(() => _health <= 0, dead));
            AnyState.AddTransition(new FunctionalTransition(() => _stunTrigger.Get(),
                stunned));

            idleState.AddTransition(new FunctionalTransition(
                () => Vector2.Distance(transform.position, _player.position) <= _startChassingRange,
                chassingPlayer));

            chassingPlayer.AddTransition(new FunctionalTransition(
                () => Vector2.Distance(transform.position, _player.position) >= _stopChassingRange,
                idleState));

            chassingPlayer.AddTransition(new FunctionalTransition(
                () => Vector2.Distance(transform.position, _player.position) <= _atackStartRange,
                prepareAtack));

        }

        public void Stun()
        {
            _stunTrigger.Set(true);
        }
    }
}
