namespace DS9.Domain;
public sealed class AccessGrants {
 private readonly Dictionary<(Guid,Guid),DateTimeOffset> grants=new();
 public void Grant(Guid patient,Guid practitioner,DateTimeOffset now,DateTimeOffset expires) {
  if(patient==Guid.Empty||practitioner==Guid.Empty||patient==practitioner||expires<=now) throw new ArgumentException("Invalid grant");
  grants[(patient,practitioner)]=expires;
 }
 public bool CanAccess(Guid p,Guid d,DateTimeOffset now)=>grants.TryGetValue((p,d),out var expires)&&now<expires;
 public bool Revoke(Guid p,Guid d)=>grants.Remove((p,d));
}
