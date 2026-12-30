-- Cloud accounts are opt-in. Only the server function can touch these tables.
create table public.relic_vault (
  player uuid primary key default gen_random_uuid(),
  credential text unique not null check (length(credential) = 64),
  account uuid unique references auth.users(id) on delete set null,
  revision integer not null default 1 check (revision > 0),
  progress jsonb not null check (jsonb_typeof(progress) = 'object' and octet_length(progress::text) <= 131072),
  modified timestamptz not null default now()
);
create table public.relic_limit (
  bucket text primary key,
  hits integer not null default 1,
  created timestamptz not null default now()
);
alter table public.relic_vault enable row level security;
alter table public.relic_limit enable row level security;
revoke all on public.relic_vault, public.relic_limit from public, anon, authenticated;
grant select,insert,update,delete on public.relic_vault, public.relic_limit to service_role;
create function public.relic_permit(slot text, ceiling integer) returns boolean
language plpgsql security invoker set search_path = '' as $$
declare used integer;
begin
  delete from public.relic_limit where created < now() - interval '2 hours';
  insert into public.relic_limit as l(bucket) values(slot)
    on conflict(bucket) do update set hits = l.hits + 1 returning hits into used;
  return used <= ceiling;
end $$;
revoke all on function public.relic_permit(text,integer) from public,anon,authenticated;
grant execute on function public.relic_permit(text,integer) to service_role;
