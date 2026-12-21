"""Original procedural foley for DEEP RELIC. Regeneration only; runtime has no Python dependency.
Run with numpy and scipy. No music, samples or third-party audio assets are used.
"""
import json, wave
from pathlib import Path
import numpy as np
from scipy import signal

RATE = 32000
ROOT = Path(__file__).resolve().parents[1] / 'Assets/Resources/DeepRelic/FX'
rng = np.random.default_rng(527947)
def t(d): return np.arange(round(d*RATE))/RATE
def env(x, a=.002, tail=.08): return np.minimum(1,x/a)*np.exp(-x/tail)
def noise(x, lo, hi):
    n = signal.sosfilt(signal.butter(2, [lo,hi], fs=RATE,btype='bandpass',output='sos'),rng.normal(size=len(x)))
    return n/(np.std(n)+1e-7)
def sweep(x, f0, f1, duration):
    f=f1+(f0-f1)*np.exp(-x/duration)
    return np.sin(2*np.pi*np.cumsum(f)/RATE)
def ring(x, freqs, decay=.07):
    return sum(np.sin(2*np.pi*x*f+rng.uniform(-.4,.4))*env(x,.0015,decay/(1+i*.55))/(1+i*.7) for i,f in enumerate(freqs))
def add(dst, src, at, gain=1):
    i=round(at*RATE); n=min(len(src),len(dst)-i)
    if n>0: dst[i:i+n]+=gain*src[:n]
def metal(d, f, decay=.09):
    x=t(d)
    return .75*ring(x,[f,f*1.48,f*2.24,f*3.81],decay)+.25*noise(x,2300,9900)*env(x,.001,.018)
def crack(x):
    return noise(x,1800,13500)*env(x,.0008,.012)
def thud(x,f=145):
    return (.8*sweep(x,f, f*.46,.027)+.32*noise(x,65,500))*env(x,.001,.07)
def whoosh(x):
    phase=np.clip(x/.21,0,1)
    return (noise(x,350,2200)*(1-phase)+noise(x,1700,9500)*phase)*np.sin(np.pi*np.clip(x/.25,0,1))**1.5*np.exp(-x/.24)
def sparkle(x,f=1100):
    return ring(x,[f,f*1.42,f*2.13,f*3.04],.13)+.15*noise(x,3500,12000)*env(x,.006,.04)
def pebble(x, f, opening):
    # Rounded impact with a hollow pitch drop and a faint crystal overtone.
    if opening:
        air = signal.sosfilt(signal.butter(2,1300,fs=RATE,output='sos'),whoosh(x))
        stone = ring(x,[543*f,925*f,1360*f],.034)
    else:
        stone = ring(x,[598*f,1026*f,1515*f],.023)
        air = noise(x,390,1260)*env(x,.0018,.006)
    body = sweep(x, (735 if opening else 810)*f, (298 if opening else 340)*f, .009)
    body *= (1-np.exp(-x/.0025))**2 * np.exp(-x/(.027 if opening else .020))
    y = .83*body + .106*stone + .045*air
    if opening:
        # Soft secondary knock, tucked into the tail of the first.
        z = np.maximum(x-.038,0)
        y += .118*sweep(z,565*f,380*f,.011)*env(z,.004,.020)
    return y

def make(i,d):
    x=t(d); y=np.zeros_like(x); f=rng.uniform(.94,1.06)
    # Sword: moving air, blade edge and a fleeting metal overtone.
    if i==1:
        y=.42*whoosh(x)+.20*noise(x,640,3600)*env(x,.016,.046)
        add(y,metal(.16,1120*f,.042),.052,.50)
        add(y,thud(t(.15),272*f),.03,.40)
    elif i==2: # Bow: string release, shaft flex and fletching.
        y=.62*ring(x,[228*f,463*f,696*f,1570*f],.055)+.14*crack(x)
        add(y,noise(t(.16),1500,5200)*env(t(.16),.018,.04),.015,.42)
    elif i==3:
        y=pebble(x,f,False)
    elif i==4: # player damage
        y=.95*thud(x,180*f)+.32*noise(x,200,2100)*env(x,.002,.085)+.13*crack(x)
    elif i==5: # upgrade
        y=.37*metal(d,490*f,.1)+.24*whoosh(x)
        add(y,sparkle(t(.24),920*f),.092,.85)
    elif i==6: # fusion, double clank and resonant burst
        add(y,metal(.22,460*f),0,.75);add(y,metal(.26,730*f),.135,.9)
        add(y,sparkle(t(.38),1300*f),.19,.7)
        y+=.24*noise(x,300,2900)*env(x,.02,.17)
    elif i==7: # sweep of a rushing pack
        y=whoosh(x)*.94+.28*sweep(x,440,90,.09)*env(x,.012,.095)
    elif i==8: # shotgun, pressure, sharp attack, mechanical tail
        y=1.1*thud(x,162*f)+.42*crack(x)+.49*noise(x,210,3910)*env(x,.001,.049)
        add(y,thud(t(.16),96*f),.019,.56)
        add(y,crack(t(.045)),.149,.16)
        add(y,metal(.15,820*f,.025),.105,.25)
        add(y,noise(t(.18),130,1400)*env(t(.18),.01,.055),.06,.28)
    elif i==9: # lantern, crystalline resonance
        y=.75*sparkle(x,1140*f)+.16*ring(x,[283*f,519*f],.15)
    elif i==10: # enemy impact
        y=.68*thud(x,220*f)+.32*noise(x,450,4200)*env(x,.002,.036)+.12*crack(x)
    elif i==11: # level up, luminous pulse (no melody)
        y=.23*whoosh(x)+.42*thud(x,185)+.18*sweep(x,280,1290,.11)*env(x,.035,.18)
        for j,hz in enumerate([587,880,1175,1760]):
            add(y,ring(t(.65),[hz,hz*2.01,hz*3.04],.17),[.06,.142,.228,.244][j],.48-.067*j)
        add(y,sparkle(t(.56),1324),.24,.19)
    elif i==12: # enemy defeated
        y=.48*pebble(x,f*.72,False)+.27*thud(x,192*f)+.16*noise(x,500,2500)*env(x,.001,.035)
        add(y,metal(.12,1460*f,.027),.06,.19)
    elif i==13: # ore collection: rock fracture then mineral chime
        y=.45*thud(x,240*f)+.37*crack(x)
        for j in range(4):
            z=t(.1);add(y,noise(z,800,6200)*env(z,.001,.026),.025+j*.025,.23/(1+j*.3))
        add(y,metal(.25,1320*f,.08),.07,.69)
    elif i==14:
        y=pebble(x,f,True)
    elif i==15: # skill select
        y=.38*metal(d,740*f,.055)+.6*sparkle(x,1500*f)
    elif i==16: # run clear, single broad resonant swell
        y=.40*thud(x,110)+.25*whoosh(x)
        add(y,ring(t(.65),[220,330,440,550,660,880,1320],.26),.053,.6)
        add(y,sparkle(t(.43),1500),.17,.45)
    elif i==17: # run failed
        y=.65*thud(x,105)+.26*noise(x,150,1400)*env(x,.02,.22)
        y+=.38*sweep(x,360,78,.16)*env(x,.016,.23)
    elif i in (18,19): # cave entry/exit, airy stone portal
        y=.54*whoosh(x)+.22*noise(x,100,850)*env(x,.035,.24)
        y+=.40*sweep(x,330 if i==18 else 100,95 if i==18 else 420,.12)*env(x,.02,.20)
        add(y,metal(.18,680 if i==18 else 1050,.07),.13,.25)
    elif i==20: # boss arrival, ominous stone rumble
        y=.60*thud(x,95)+.55*noise(x,65,520)*env(x,.035,.28)
        y+=.20*sweep(x,188,65,.17)*env(x,.03,.25)
        add(y,crack(t(.13)),.2,.25)
    elif i==21: # forge hammer on anvil
        y=.54*thud(x,200*f)+.81*metal(d,825*f,.16)
    elif i==22: # chest latch and coin scatter
        y=.45*thud(x,160*f)+.25*crack(x)
        for j in range(4): add(y,metal(.19,(1250+180*j)*f,.05),.06+j*.034,.5/(1+j*.18))
    elif i==23: # rare crystal loot
        y=.35*crack(x)+.38*metal(d,840*f,.12)
        add(y,sparkle(t(.42),1360*f),.085,.82)
    elif i==24: # mining strikes (not the reward)
        y=.55*metal(d,665*f,.035)+.38*thud(x,260*f)+.28*crack(x)
    elif i==25: # meteor
        y=.78*thud(x,115)+.46*noise(x,100,2800)*env(x,.004,.12)+.24*crack(x)
    elif i==26: # wide blade/ice wave
        y=.65*whoosh(x)+.35*metal(d,1160*f,.09)
    elif i==27: # lightning, electric cracks
        y=.27*thud(x,190)+.23*noise(x,500,9000)*env(x,.004,.11)
        for j in range(5): add(y,crack(t(.045)),j*.019,.75/(1+j*.25))
    elif i==28: # projectile crystals
        y=.39*whoosh(x)
        for j in range(3): add(y,metal(.16,(970+j*180)*f,.04),j*.029,.54)
    elif i==29: # vortex
        y=.7*whoosh(x)+.25*noise(x,300,1900)*env(x,.04,.17)
        y+=.3*sweep(x,380,105,.16)*env(x,.025,.165)
    elif i==30: # blast
        y=.85*thud(x,127)+.58*noise(x,150,3800)*env(x,.002,.12)+.28*crack(x)
    elif i==31: # sale / currency
        for j in range(3): add(y,metal(.18,(1390+150*j)*f,.07),j*.038,.7/(1+j*.2))
    elif i==32: # boss defeat
        y=.8*thud(x,83)+.54*noise(x,90,1600)*env(x,.003,.24)
        add(y,metal(.3,520,.11),.13,.55)
    elif i==33: # expedition start
        y=.42*whoosh(x)+.45*thud(x,128)
        add(y,metal(.24,620,.1),.085,.65)
    elif i==34: # critical hit
        y=.7*thud(x,190*f)+.45*crack(x)
        add(y,metal(.15,1400*f,.045),.014,.48)
    elif i==35: # rockfall
        y=.82*thud(x,98)+.40*noise(x,100,3600)*env(x,.003,.18)
        for j in range(4): add(y,crack(t(.08)),.03+j*.05,.23)
    elif i==36: # cave found
        y=.45*whoosh(x)+.58*sparkle(x,970)
    elif i==37: # tiny hollow crystal pickup, with four steps in register
        y=.85*pebble(x,f*1.46,False)+.16*ring(x,[1204*f,1810*f],.028)
    elif i in (38,39,40): # magnetic pull, awakening and combo accent
        root={38:310,39:184,40:453}[i]
        y=.39*whoosh(x)+.52*sweep(x,root,root*3.6,.064)*env(x,.009,.11)
        add(y,ring(t(.38),[root*2,root*3,root*4,root*6],.112),.064,.59)
        if i==39:
            add(y,thud(t(.4),145),.18,.7)
            add(y,sparkle(t(.61),1108),.236,.65)
    elif i in (41,42,52,56):
        y=.85*thud(x,164*f)+.35*noise(x,90,1130)*env(x,.003,.103)
        if i==41: y+=.42*sweep(x,450,140,.074)*env(x,.014,.12)
        if i==56: add(y,whoosh(t(.24)),.006,.64)
        for k in range(5 if i==42 else 2):
            add(y,metal(.13,(597+310*k)*f,.035),.019+k*.021,.38/(1+k*.31))
    elif i in (43,46,49,51,54,57):
        root={43:1435,46:781,49:988,51:440,54:349,57:671}[i]*f
        y=.26*whoosh(x)+.26*thud(x,root*.34)
        for k in range(3):
            add(y,ring(t(.34),[root*(1+k*.24),root*(2.01+k*.18)],.097),.039*k,.54-.08*k)
        if i==51: y+=.34*crack(x)
    elif i in (44,45,47,48,53,55):
        cutoff={44:1720,45:4820,47:870,48:3790,53:3160,55:6200}[i]
        y=.38*noise(x,170,cutoff)*env(x,.022,.081)+.3*whoosh(x)
        y+=.32*sweep(x,cutoff*.21,114,.068)*env(x,.02,.084)
        if i==55: y+=.35*metal(d,1690*f,.04)
        if i in (45,48): add(y,thud(t(.23),157*f),.066,.57)
    elif i in (50,58):
        y=.32*noise(x,730,3920)*env(x,.001,.045)
        for hz in [514,532,1028]:
            y+=.29*sweep(x,hz*f,hz*(.3 if i==58 else 1.64),.089)*env(x,.003,.116)
        if i==50: add(y,crack(t(.06)),.062,.20)
    elif i==59:
        # A short, pitched pick head followed by dislodged grit.
        y=.46*metal(d,1290*f,.046)+.56*thud(x,324*f)+.18*crack(x)
        add(y,metal(.12,764*f,.025),.032,.19)
        add(y,noise(x,1300,6700)*env(x,.007,.035),.042,.083)
    elif i in (60,61,63):
        # Stagger the fragments. The linked deposit has a brighter, rising tail.
        landing=i==63
        y=1.03*thud(x,(128 if landing else 172)*f)+.44*noise(x,95,1900)*env(x,.004,.095)
        y+=.31*crack(x) if not landing else .46*ring(x,[178,290,356],.083)
        for j in range(12):
            z=t(.16)
            flake=ring(z,[rng.uniform(370,1350),rng.uniform(1600,2650)],.029)+.48*crack(z)
            add(y,flake,.012+.37*(j/12)**2,.21*(1-j/17))
        if not landing:
            add(y,sparkle(t(.43),f*(1340 if i==61 else 835)),.054,.29)
        if i==61:
            add(y,sweep(x,109,450,.15)*env(x,.036,.154),.01,.35)
            add(y,thud(t(.36),172),.089,.59)
            add(y,sparkle(t(.52),1712*f),.18,.17)
        if landing:
            add(y,noise(x,130,790)*env(x,.03,.092),.05,.27)
    elif i==62:
        # The fracture travels for 480 ms before the floor drops. Air accelerates
        # independently of the receding stone rumble and cuts before contact.
        y=.40*noise(x,62,290)*np.interp(x,[0,.05,.46,.49,1,1.75,d],[0,.18,.84,1,.36,0,0])
        for j in range(34):
            z=t(.32)
            chip=.56*thud(z,rng.uniform(153,410))+.24*crack(z)+.19*noise(z,510,3600)*env(z,.002,.05)
            add(y,chip,rng.uniform(.01,.51) if j<17 else rng.uniform(.53,1.65),.71 if j<17 else .41)
        add(y,1.05*thud(x,117)+.50*noise(x,90,1680)*env(x,.003,.143),.475)
        y+=.22*noise(x,180,2100)*np.interp(x,[0,.42,1,1.9,2.55,d],[0,0,.49,.26,.83,0])
        y+=.14*sweep(x,718,119,1.4)*np.sin(np.pi*x/d)**2
    # Sculpt the high end for phone speakers, with a short stone-room reflection.
    if i not in (3,14,37):
        body=signal.sosfilt(signal.butter(2,2050,fs=RATE,output='sos'),y)
        y=.60*y+.51*body
        if i in (4,8,10,12,20,25,30,32,34,35,42,52,56):
            y+=.19*ring(x,[194*f,299*f,411*f],.053)
        elif i in (5,6,9,13,15,16,18,19,21,22,23,24,28,31,33,36):
            add(y,ring(t(.25),[743*f,1113*f,1487*f],.061),.039,.21)
    # Natural short early reflections. Leave headroom, remove DC and smooth both ends.
    direct=y.copy()
    for delay,g in [(0.013,.104),(.037,.065),(.061,.035)]:
        add(y,signal.sosfilt(signal.butter(1,3600,fs=RATE,output='sos'),direct),delay,g)
    y=signal.sosfilt(signal.butter(2,48,btype='highpass',fs=RATE,output='sos'),y)
    y=np.tanh(y*1.12)
    y*=np.minimum(1,x/.001)*np.minimum(1,(d-x)/.021)
    y*=.90/max(abs(y).max(),1e-7)
    return y

# ID, description, duration, variations, gain, cooldown, priority, pitch spread.
specs=[
(1,'sword',.28,3,.74,.055,2,.075),(2,'bow',.22,3,.69,.055,2,.065),(3,'tap',.085,2,.226,.045,1,.022),
(4,'player_hurt',.29,2,.8,.12,5,.05),(5,'enhance',.39,1,.8,.12,5,.025),(6,'fusion',.66,1,.88,.16,6,.015),
(7,'horde',.29,2,.68,.085,3,.06),(8,'shotgun',.37,3,.82,.07,3,.06),(9,'lantern',.42,2,.68,.2,4,.025),
(10,'enemy_hit',.17,3,.32,.097,1,.12),(11,'level_up',.85,1,.84,.2,6,.015),(12,'enemy_defeat',.25,3,.36,.106,2,.11),
(13,'ore_pickup',.39,2,.78,.1,4,.065),(14,'menu_open',.20,2,.30,.06,2,.024),(15,'skill_select',.34,1,.74,.12,5,.02),
(16,'clear',.80,1,.89,.24,7,.008),(17,'failed',.65,1,.79,.25,7,.008),(18,'cave_enter',.57,1,.7,.2,5,.025),
(19,'cave_exit',.52,1,.7,.2,5,.025),(20,'boss_arrival',.79,1,.86,.3,7,.02),(21,'forge',.47,2,.75,.12,5,.045),
(22,'chest',.43,2,.8,.12,5,.035),(23,'rare_ore',.57,1,.87,.18,6,.025),(24,'mining_strike',.20,3,.65,.1,2,.12),
(25,'meteor',.43,1,.65,.14,3,.07),(26,'blade_wave',.30,1,.60,.12,3,.07),(27,'lightning',.30,2,.60,.12,3,.06),
(28,'crystals',.31,1,.56,.12,3,.06),(29,'vortex',.40,1,.62,.14,3,.055),(30,'blast',.41,1,.68,.14,3,.05),
(31,'sale',.34,2,.63,.10,4,.055),(32,'boss_defeat',.66,1,.89,.3,7,.02),(33,'descent_start',.45,1,.68,.2,4,.025),
(34,'critical',.25,2,.53,.085,2,.08),(35,'rockfall',.40,1,.64,.2,3,.07),(36,'cave_found',.42,1,.61,.2,4,.035)]
specs += [(37,'crystal',.113,4,.235,.062,1,.058),(38,'magnet',.48,1,.55,.35,4,.018),
 (39,'awaken',.84,1,.77,.31,6,.016),(40,'combo',.38,2,.51,.36,4,.05),
 (41,'boss_charge',.3,1,.53,.21,4,.03),(42,'armor_break',.46,2,.69,.15,5,.04)]
for index,name in enumerate(['ice','poison','flame','orbit','gravity','missile','spirit','reflection','spear','quake','clone','sigil','twins','greatsword','staff','beam']):
    specs.append((43+index,name,.26 if index==12 else .45,2 if index>=12 else 1,.54 if index!=12 else .43,.12,3,.045))
specs += [(59,'vein_strike',.23,3,.54,.13,3,.055),(60,'vein_break',.68,2,.78,.18,6,.03),
          (61,'chain_break',.92,2,.86,.18,6,.025),(62,'stratum_fall',2.67,1,.92,1,7,0),
          (63,'stratum_landing',.70,1,.82,.25,7,.012)]
ROOT.mkdir(parents=True,exist_ok=True)
chunks=[]; pos=0; sounds=[]
for i,name,d,n,g,gap,p,spread in specs:
    takes=[]
    for j in range(n):
        a=make(i,d); b=np.round(a*32767).astype('<i2')
        assert np.isfinite(a).all() and np.max(abs(a))<=.901 and np.std(a)>.016 and abs(a[0])<.001 and abs(a[-1])<.01
        takes.append(dict(start=pos,length=len(b)));pos+=len(b);chunks.append(b)
    sounds.append(dict(id=i,name=name,gain=g,gap=gap,priority=p,pitch=spread,takes=takes))
with wave.open(str(ROOT/'Bank.wav'),'wb') as out:
    out.setparams((1,2,RATE,0,'NONE',''));out.writeframes(np.concatenate(chunks).tobytes())
(ROOT/'Catalog.json').write_text(json.dumps(dict(sampleRate=RATE,sounds=sounds),ensure_ascii=False,indent=2)+'\n')
print(f'{len(sounds)} sounds, {len(chunks)} distinct takes, {pos/RATE:.2f}s, {pos*2+44} bytes')
