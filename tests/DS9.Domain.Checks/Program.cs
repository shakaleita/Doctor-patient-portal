using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var g=new AccessGrants(); var p=Guid.NewGuid(); var d=Guid.NewGuid(); var now=DateTimeOffset.UnixEpoch; Check(!g.CanAccess(p,d,now)); g.Grant(p,d,now,now.AddHours(1)); Check(g.CanAccess(p,d,now)); Check(!g.CanAccess(p,Guid.NewGuid(),now)); Check(!g.CanAccess(p,d,now.AddHours(1))); Check(g.Revoke(p,d)); Check(!g.CanAccess(p,d,now)); Reject(()=>g.Grant(p,d,now,now));
Console.WriteLine($"PASS: {passed} domain assertions");
