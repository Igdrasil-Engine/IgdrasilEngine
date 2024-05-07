namespace IgdrasilEngine.Engine.Core.Events;


public delegate void GameAction();
public delegate void GameAction<in T0>(T0 t0);
public delegate void GameAction<in T0, in T1>(T0 t0, T1 t1);
public delegate void GameAction<in T0, in T1, in T2>(T0 t0, T1 t1, T2 t2);
public delegate void GameAction<in T0, in T1, in T2, in T3>(T0 t0, T1 t1, T2 t2, T3 t3);