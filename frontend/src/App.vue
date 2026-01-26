<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue'

interface RankInfo {
  tier: string
  division: string
  lp: number
  icon: string
}

interface Summoner {
  puuid: string
  name: string
  level: number
  icon: string // id or url
  rankInfo: {
    solo: RankInfo
    flex: RankInfo
  }
  kda: [number, number, number] // K, D, A
  recentGames: Array<{
    championId: number
    win: boolean
    kills: number
    deaths: number
    assists: number
  }>
}

const connected = ref(false)
const summoners = ref<Summoner[]>([])

// Mock Data for Dev layout
const mockSummoners: Summoner[] = [
  {
    puuid: '1',
    name: 'Hide on bush',
    level: 688,
    icon: 'profileicon/1234.png',
    rankInfo: {
      solo: { tier: 'CHALLENGER', division: 'I', lp: 1200, icon: '' },
      flex: { tier: 'GRANDMASTER', division: 'I', lp: 500, icon: '' }
    },
    kda: [5.2, 2.1, 8.5],
    recentGames: [
      { championId: 1, win: true, kills: 10, deaths: 2, assists: 15 },
      { championId: 2, win: false, kills: 3, deaths: 5, assists: 2 }
    ]
  },
  {
    puuid: '2',
    name: 'ShowMaker',
    level: 520,
    icon: 'profileicon/4321.png',
    rankInfo: {
      solo: { tier: 'CHALLENGER', division: 'I', lp: 1100, icon: '' },
      flex: { tier: 'MASTER', division: 'I', lp: 200, icon: '' }
    },
    kda: [4.8, 3.0, 7.2],
    recentGames: [
      { championId: 3, win: true, kills: 8, deaths: 4, assists: 10 },
      { championId: 4, win: true, kills: 12, deaths: 1, assists: 8 }
    ]
  }
]

// To handle message from C#
const handleMessage = (event: any) => {
  if (!event.data) return
  if (typeof event.type === 'string' && event.type === 'webpackWarnings') return // Ignore webpack

  try {
    const msg = JSON.parse(event.data)
    if (msg.type === 'status') {
      connected.value = msg.connected
    } else if (msg.type === 'summoners_data') {
      summoners.value = msg.data
    }
  } catch (e) {
    console.error("Parse error", e)
  }
}

onMounted(() => {
  // Setup bridge
  if ((window as any).chrome && (window as any).chrome.webview) {
    (window as any).chrome.webview.addEventListener('message', handleMessage);
  } else {
    // Dev mode fallback
    summoners.value = mockSummoners
    connected.value = true
  }

  // Request initial data
  // (window as any).external.sendMessage("get_summoners") 
  // Photino specific:
  (window as any).external?.sendMessage("connect");
})

</script>

<template>
  <div class="dashboard">
    <div class="header">
      <h1>Game Info</h1>
      <span class="status" :class="{ linked: connected }">
        {{ connected ? 'Connected' : 'Disconnected' }}
      </span>
    </div>

    <div class="summoner-list">
      <div v-for="s in summoners" :key="s.puuid" class="summoner-card">
        
        <!-- Icon & Level -->
        <div class="avatar-section">
          <div class="avatar-frame">
            <!-- Use placeholder if no icon url logic yet -->
            <img :src="`https://raw.communitydragon.org/latest/plugins/rcp-be-lol-game-data/global/default/v1/profile-icons/${50}.jpg`" alt="icon" /> 
            <span class="level">{{ s.level }}</span>
          </div>
        </div>

        <!-- Info -->
        <div class="info-section">
          <div class="name">{{ s.name }}</div>
          <div class="rank">
            <span class="solo">S: {{ s.rankInfo.solo.tier }} {{ s.rankInfo.solo.division }} ({{ s.rankInfo.solo.lp }}LP)</span>
          </div>
          <div class="kda">
             KDA: {{ ((s.kda[0] + s.kda[2]) / Math.max(1, s.kda[1])).toFixed(2) }}
             <span class="detail">({{s.kda[0]}}/{{s.kda[1]}}/{{s.kda[2]}})</span>
          </div>
        </div>

        <!-- Recent Games -->
        <div class="games-section">
          <div v-for="(g, idx) in s.recentGames" :key="idx" class="game-dot" :class="{ win: g.win, lose: !g.win }">
             {{ g.win ? 'W' : 'L' }}
          </div>
        </div>

      </div>
    </div>
  </div>
</template>

<style scoped>
.dashboard {
  padding: 20px;
  background-color: #1e1e1e;
  color: white;
  height: 100vh;
  font-family: 'Segoe UI', sans-serif;
}

.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.status {
  color: #ff4444;
}
.status.linked {
  color: #44ff44;
}

.summoner-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.summoner-card {
  display: flex;
  align-items: center;
  background: #2d2d2d;
  padding: 10px;
  border-radius: 8px;
  border-left: 4px solid #444;
}

.avatar-section {
  position: relative;
  margin-right: 15px;
}

.avatar-frame img {
  width: 50px;
  height: 50px;
  border-radius: 50%;
  border: 2px solid #555;
}

.level {
  position: absolute;
  bottom: -5px;
  right: -5px;
  background: #333;
  font-size: 10px;
  padding: 2px 4px;
  border-radius: 4px;
}

.info-section {
  flex: 1;
}

.name {
  font-weight: bold;
  font-size: 1.1em;
  color: #ddd;
}

.rank {
  font-size: 0.9em;
  color: #888;
}

.kda {
  font-size: 0.9em;
  color: #aaa;
}
.kda .detail {
  font-size: 0.8em;
  opacity: 0.7;
}

.games-section {
  display: flex;
  gap: 4px;
}

.game-dot {
  width: 20px;
  height: 20px;
  border-radius: 4px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 10px;
  font-weight: bold;
}

.game-dot.win {
  background-color: #2b7a3e;
  color: #fff;
}

.game-dot.lose {
  background-color: #8a2b2b;
  color: #fff;
}
</style>
