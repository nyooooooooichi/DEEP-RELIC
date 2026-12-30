// Only public game data crosses the device boundary. The sign-in key is random,
// shown on creation and never included in a save, URL or application log.
const origin = "https://deep-relic-nova.onrender.com"
const endpoint = Deno.env.get("SUPABASE_URL")!
const keys = JSON.parse(Deno.env.get("SUPABASE_SECRET_KEYS") || "{}")
const secret = keys.default || Deno.env.get("SUPABASE_SERVICE_ROLE_KEY")!
const alphabet = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ"
const enc = new TextEncoder()
const headers = {
  "Access-Control-Allow-Origin": origin, "Access-Control-Allow-Methods": "POST, OPTIONS",
  "Access-Control-Allow-Headers": "content-type", "Cache-Control": "no-store",
  "Content-Type": "application/json", "Vary": "Origin"
}
function result(status:number, data:object={}) {
  return new Response(JSON.stringify(data),{status,headers})
}
async function hash(input:string){
  const value=await crypto.subtle.digest("SHA-256",enc.encode(input))
  return Array.from(new Uint8Array(value), x=>x.toString(16).padStart(2,"0")).join("")
}
async function database(path:string, method="GET", data?:object){
  const h:Record<string,string>={apikey:secret,"Content-Type":"application/json","Prefer":"return=representation"}
  if(!secret.startsWith("sb_secret_"))h.Authorization="Bearer "+secret
  const response=await fetch(endpoint+"/rest/v1/"+path,{method,headers:h,body:data?JSON.stringify(data):undefined})
  if(!response.ok) throw Error("storage")
  return await response.json()
}
async function permit(ip:string, action:string,max:number){
  const slot=await hash([secret,action,ip,Math.floor(Date.now()/3600000)].join("/"))
  return await database("rpc/relic_permit","POST",{slot,ceiling:max})
}
function valid(game:Record<string,unknown>){
  if(!game||game.version!==1||game.prologuePending!==false||!Number.isInteger(game.savedAt))return false
  if(!Number.isInteger(game.depth)||Number(game.depth)<1||Number(game.depth)>1000000||
      !Number.isInteger(game.playerLv)||Number(game.playerLv)<1||Number(game.playerLv)>100)return false
  for(const [key,size] of Object.entries({stock:20,levels:12,copies:12,ranks:12,buildings:3,lessons:5})){
    if(!Array.isArray(game[key])||game[key].length!==size)return false
  }
  const integer=(v:unknown)=>Number.isSafeInteger(v)&&Number(v)>=0&&Number(v)<=2147483647
  return Object.entries(game).every(([k,v])=>/^[a-z][a-zA-Z0-9]{0,35}$/.test(k)&&
    (typeof v==="boolean"||integer(v)||(Array.isArray(v)&&v.every(integer))))
}
Deno.serve(async req=>{
  if(req.headers.has("origin")&&req.headers.get("origin")!==origin)return result(403)
  if(req.method==="OPTIONS")return result(200)
  if(req.method!=="POST"||!req.headers.get("content-type")?.startsWith("application/json"))return result(400)
  try{
    if(Number(req.headers.get("content-length"))>100000)return result(413)
    let size=0, raw=""
    if(!req.body)return result(400)
    const decoder=new TextDecoder()
    for await(const chunk of req.body){
      size+=chunk.length
      if(size>100000)return result(413)
      raw+=decoder.decode(chunk,{stream:true})
    }
    const {op,key,revision,progress,bearer}=JSON.parse(raw+decoder.decode())
    const ip=(req.headers.get("x-forwarded-for")||"native").split(",")[0].trim()
    if(!["create","read","write","link","social","delete"].includes(op))return result(400)
    if((op==="write"||op==="create")&&!valid(progress))return result(422)
    if(!await permit(ip,op==="create"?"signup":"access",op==="create"?12:240))return result(429)
    const code=op==="create"?Array.from(crypto.getRandomValues(new Uint8Array(32)),c=>alphabet[c&31]).join(""):key
    if(op!=="social"&&(typeof code!=="string"||!/^[2-9A-HJ-NP-Z]{32}$/.test(code)))return result(401)
    let account=""
    if(op==="link"||op==="social"){
      if(typeof bearer!=="string"||!bearer)return result(401)
      const auth=await fetch(endpoint+"/auth/v1/user",{headers:{apikey:secret,Authorization:"Bearer "+bearer}})
      if(!auth.ok)return result(401)
      const user=await auth.json()
      if(!user.identities?.some((x:{provider:string})=>["google","apple"].includes(x.provider)))return result(401)
      account=user.id
    }
    const credential=op==="social"?"":await hash("relic-v1/"+code)
    const filter=op==="social"?"account=eq."+encodeURIComponent(account):"credential=eq."+credential
    const cols="select=player,revision,modified,progress"
    const table="relic_vault?"+cols
    const path=table+"&"+filter
    let rows
    if(op==="create"){
      rows=await database(table,"POST",{credential,progress})
    }else if(op==="read"||op==="social"){
      rows=await database(path)
    }else {
      if(!Number.isInteger(revision)||revision<1)return result(400)
      if(op==="link"&&(await database("relic_vault?select=player&account=eq."+encodeURIComponent(account))).length)return result(409)
      const guard=path+"&revision=eq."+revision+(op==="link"?"&account=is.null":"")
      if(op==="delete")rows=await database(guard,"DELETE")
      else rows=await database(guard,"PATCH",{
        ...(op==="link"?{account}:{progress}),revision:revision+1,modified:new Date().toISOString()
      })
      if(!rows.length)return result(409)
    }
    if(!rows.length)return result(401)
    if(op==="delete")return result(200,{deleted:true})
    return result(200,{...rows[0],key:op==="create"?code:""})
  }catch(e){return result(e instanceof SyntaxError?400:503)}
})
