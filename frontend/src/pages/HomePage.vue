<script setup lang="ts">
import { ref, onMounted, inject, type Ref } from 'vue'
import { backend } from '@/rpc'
import { Wifi, WifiOff, Loader2, RefreshCw, Rocket, Gamepad2, Settings } from 'lucide-vue-next'

// 注入全局状态
const isConnected = inject<Ref<boolean>>('isConnected', ref(false))
const gamePhase = inject<Ref<string>>('gamePhase', ref('None'))

// 本地状态
const connecting = ref(false)
const clientPath = ref<string | null>(null)
const startingClient = ref(false)
const error = ref('')

// 自动连接
const tryConnect = async () => {
  connecting.value = true
  error.value = ''
  
  try {
    const success = await backend.connect()
    isConnected.value = success
    
    if (success) {
      const phase = await backend.getGamePhase()
      gamePhase.value = phase
    } else {
      error.value = '未检测到游戏客户端'
    }
  } catch (e: any) {
    error.value = e.message || '连接失败'
  } finally {
    connecting.value = false
  }
}

// 启动客户端
const startClient = async () => {
  startingClient.value = true
  error.value = ''
  
  try {
    const success = await backend.startLolClient()
    if (success) {
      setTimeout(() => {
        tryConnect()
      }, 5000)
    } else {
      error.value = '未找到游戏客户端，请手动启动'
    }
  } catch (e: any) {
    error.value = e.message || '启动失败'
  } finally {
    startingClient.value = false
  }
}

// 查找客户端路径
const findClientPath = async () => {
  try {
    clientPath.value = await backend.findLolClientPath()
  } catch {
    clientPath.value = null
  }
}

// 获取游戏阶段中文
const getPhaseName = (phase: string) => {
  const phaseMap: Record<string, string> = {
    'None': '未开始',
    'Lobby': '房间中',
    'Matchmaking': '匹配中',
    'ReadyCheck': '确认对局',
    'ChampSelect': '选择英雄',
    'InProgress': '游戏中',
    'WaitingForStats': '等待结算',
    'EndOfGame': '游戏结束'
  }
  return phaseMap[phase] || phase
}

onMounted(async () => {
  await findClientPath()
  await tryConnect()
})
</script>

<template>
  <div class="h-full bg-gradient-to-br from-slate-50 to-slate-100 p-8 overflow-y-auto">
    <div class="max-w-2xl mx-auto space-y-8">
      <!-- 页面标题 -->
      <div class="text-center">
        <h1 class="text-3xl font-bold text-slate-800 mb-2">LoL Helper</h1>
        <p class="text-slate-600">英雄联盟助手控制面板</p>
      </div>

      <!-- Status Card -->
      <div class="bg-white rounded-2xl shadow-lg border border-slate-200 p-8">
        <div class="flex items-center gap-6">
          <div class="flex-shrink-0">
            <div 
              class="w-16 h-16 rounded-full flex items-center justify-center"
              :class="[
                connecting ? 'bg-blue-100' : 
                isConnected ? 'bg-green-100' : 'bg-red-100'
              ]"
            >
              <Loader2 v-if="connecting" class="w-8 h-8 text-blue-600 animate-spin" />
              <Wifi v-else-if="isConnected" class="w-8 h-8 text-green-600" />
              <WifiOff v-else class="w-8 h-8 text-red-500" />
            </div>
          </div>
          <div class="flex-1">
            <h2 class="text-2xl font-bold text-slate-800">
              {{ connecting ? '正在连接...' : (isConnected ? '已连接' : '未连接') }}
            </h2>
            <p v-if="isConnected" class="text-slate-600 mt-1">
              游戏状态: 
              <span class="inline-flex items-center px-3 py-1 rounded-full text-sm font-medium bg-blue-100 text-blue-800">
                {{ getPhaseName(gamePhase) }}
              </span>
            </p>
            <p v-else-if="error" class="text-red-600 font-medium mt-1">{{ error }}</p>
            <p v-else class="text-slate-500 mt-1">请确保英雄联盟客户端已启动</p>
          </div>
        </div>
      </div>

      <!-- Actions -->
      <div v-if="!isConnected && !connecting" class="flex justify-center gap-4">
        <button 
          class="px-6 py-3 bg-blue-600 hover:bg-blue-700 text-white font-medium rounded-xl shadow-md hover:shadow-lg transition-all flex items-center gap-2" 
          @click="tryConnect" 
          :disabled="connecting"
        >
          <RefreshCw class="w-5 h-5" />
          重新连接
        </button>
        <button 
          class="px-6 py-3 bg-white hover:bg-slate-50 text-slate-700 font-medium rounded-xl shadow-md border border-slate-200 hover:shadow-lg transition-all flex items-center gap-2" 
          @click="startClient" 
          :disabled="startingClient"
        >
          <Rocket class="w-5 h-5" />
          {{ startingClient ? '启动中...' : '启动游戏客户端' }}
        </button>
      </div>

      <!-- Quick Actions (when connected) -->
      <div v-if="isConnected" class="bg-white rounded-2xl shadow-lg border border-slate-200 p-6">
        <h3 class="text-lg font-bold text-slate-800 mb-4 flex items-center gap-2">
          <Gamepad2 class="w-5 h-5 text-blue-600" />
          快捷操作
        </h3>
        <div class="grid grid-cols-2 gap-4">
          <router-link 
            to="/game" 
            class="flex items-center justify-center gap-2 px-4 py-4 bg-blue-50 hover:bg-blue-100 text-blue-700 font-medium rounded-xl transition-colors border border-blue-200"
          >
            <Gamepad2 class="w-5 h-5" />
            查看对局
          </router-link>
          <router-link 
            to="/settings" 
            class="flex items-center justify-center gap-2 px-4 py-4 bg-slate-50 hover:bg-slate-100 text-slate-700 font-medium rounded-xl transition-colors border border-slate-200"
          >
            <Settings class="w-5 h-5" />
            自动设置
          </router-link>
        </div>
      </div>

      <!-- Client Path -->
      <div v-if="clientPath" class="text-center">
        <p class="text-sm text-slate-500 bg-slate-100 px-4 py-2 rounded-lg inline-block font-mono">
          客户端路径: {{ clientPath }}
        </p>
      </div>
    </div>
  </div>
</template>
