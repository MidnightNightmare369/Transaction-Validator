namespace AppLecturaTxt;

public class Row
{
	private Int32 fId;	
	public Int32 Id 
	{ 
		get { return fId; }
		set { fId = value; }
	}
	
	private Int32 fSequence;
	public Int32 Sequence 
	{ 
		get { return fSequence; }
		set { fSequence = value; }
	}
	
	private String fServiceName; 
	public String ServiceName 
	{ 
		get { return fServiceName; }
		set { fServiceName = value; }
	}
	
	private String fServiceState; 
	public String ServiceState 
	{ 
		get { return fServiceState; }
		set { fServiceState = value; }
	}
	
	private Decimal fCashValue; 
	public Decimal CashValue 
	{ 
		get { return fCashValue; }
		set { fCashValue = value; }
	}
	
	private Int32 fTellerId; 
	public Int32 TellerId 
	{ 
		get { return fTellerId; }
		set { fTellerId = value; }
	}

	private DateTime fDateSettlement;
	public DateTime DateSettlement
	{
		get { return fDateSettlement; }
		set { fDateSettlement = value; }
	}

	public Row(Int32 id, Int32 sequence, String serviceName, String serviceState, Decimal cashValue, Int32 tellerId, DateTime dateSettlement)
	{
		fId = id;
		fSequence = sequence;
		fServiceName = serviceName;
		fServiceState = serviceState;
		fCashValue = cashValue;
		fTellerId = tellerId;
		fDateSettlement = dateSettlement;
	}
}
