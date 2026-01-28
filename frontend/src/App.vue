<script setup lang="ts">
import { ref, onMounted } from 'vue'
import GamePage from '@/pages/GamePage.vue'
import type { GameSessionInfo } from '@/types'
import { createMockData } from '@/types'

// 状态
const isConnected = ref(false)
const gamePhase = ref('None')
const gameInfo = ref<GameSessionInfo | null>(null)
const loading = ref(false)
const errorMessage = ref('')

// Photino 消息桥
const sendMessage = (action: string) => {
  const msg = JSON.stringify({ action })
  ;(window as any).external?.sendMessage?.(msg)
}

// 消息处理
const handleMessage = (event: any) => {
  // 处理 Photino postMessage
  const data = event.data || event
  if (!data || typeof data !== 'string') return
  
  try {
    const msg = JSON.parse(data)
    console.log('[App] Received:', msg.type)
    
    switch (msg.type) {
      case 'status':
        isConnected.value = msg.connected
        if (msg.connected) errorMessage.value = ''
        loading.value = false
        break
        
      case 'game_phase':
        gamePhase.value = msg.phase
        break
        
      case 'game_info':
        gameInfo.value = msg.data
        loading.value = false
        break
        
      case 'error':
        errorMessage.value = msg.message
        loading.value = false
        break
    }
  } catch (e) {
    // 忽略解析错误
  }
}

// 操作
const connect = () => {
  loading.value = true
  sendMessage('connect')
}

const refresh = () => {
  loading.value = true
  sendMessage('get_game_info')
}

const loadMock = () => {
  loading.value = true
  // 开发模式本地 mock
  if (!(window as any).external?.sendMessage) {
    setTimeout(() => {
      gameInfo.value = createMockData()
      gamePhase.value = 'InProgress'
      isConnected.value = true
      loading.value = false
    }, 300)
  } else {
    sendMessage('get_mock_data')
    
    // 超时保护：如果2秒内没有收到数据，降级使用本地 Mock 数据
    setTimeout(() => {
      if (loading.value) {
        console.warn('[App] Mock data timeout, falling back to local data')
        gameInfo.value = createMockData()
        gamePhase.value = 'InProgress'
        // 注意：isConnected 保持当前状态或者设为 false，因为确实没连上后端
        loading.value = false
        // 可选：提示用户
        // errorMessage.value = '连接后端超时，使用本地演示数据'
      }
    }, 2000)
  }
}

// 初始化
onMounted(() => {
  // 监听消息
  window.addEventListener('message', handleMessage)
  
  // Photino 原生回调
  if ((window as any).external?.receiveMessage) {
    (window as any).external.receiveMessage(handleMessage)
  }
  
  // 立即加载 Mock 数据，让界面快速显示
  console.log('[App] Auto loading mock data on startup')
  loadMock()
  
  // 然后尝试连接 LCU（如果可用）
  if ((window as any).external?.sendMessage) {
    setTimeout(() => {
      console.log('[App] Attempting LCU connection...')
      sendMessage('connect')
    }, 1000)
  }
})
</script>

<template>
  <GamePage 
    :is-connected="isConnected"
    :game-phase="gamePhase"
    :game-info="gameInfo"
    :loading="loading"
    :error-message="errorMessage"
    @connect="connect"
    @refresh="refresh"
    @mock="loadMock"
  />
</template>

<style>
/* 全局样式在 style.css 中定义 */
</style>
