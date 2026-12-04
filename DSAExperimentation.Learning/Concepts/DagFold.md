# DAG fold

The graph fold with acyclicity taken as trusted: the topology's `IDagTopology` promise makes cycle
detection and the visiting set unnecessary, while the memo that evaluates a shared descendant once
stays. The library implementation is `DagFold`.
