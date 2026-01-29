<script setup lang="ts">
import { ref, onMounted, provide, watch } from 'vue'
import { useRoute } from 'vue-router'
import MainLayout from '@/layouts/MainLayout.vue'
import type { GameSessionInfo } from '@/types'
import { createMockData } from '@/types'

// 状态（开发模式默认连接成功）  蛀牙用于测试
const isConnected = ref(true)
const gamePhase = ref('None')
const gameInfo = ref<GameSessionInfo | null>(null)
const loading = ref(false)
const errorMessage = ref('')

const route = useRoute()

// Route-based Theme Switching
watch(
  () => route.path,
  (path) => {
    const isGamePage = path === '/game' || path.startsWith('/game')
    const theme = isGamePage ? 'dark' : 'light'
    document.documentElement.setAttribute('data-theme', theme)
    // Optional: Add class to body for extra specificity if needed
    if (isGamePage) {
      document.body.classList.add('dark-theme')
    } else {
      document.body.classList.remove('dark-theme')
    }
  },
  { immediate: true }
)

// 提供状态给子组件
provide('isConnected', isConnected)
provide('gamePhase', gamePhase)
provide('gameInfo', gameInfo)
provide('loading', loading)
provide('errorMessage', errorMessage)

// Photino 消息桥
const sendMessage = (action: string) => {
  const msg = JSON.stringify({ action })
  ;(window as any).external?.sendMessage?.(msg)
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
  
  // 不管环境如何，先立即使用本地 mock 数据
  setTimeout(() => {
    if (!gameInfo.value) {
      console.log('[App] Loading local mock data')
      gameInfo.value = createMockData()
      gamePhase.value = 'InProgress'
      loading.value = false
    }
  }, 100)
  
  // 如果在 Photino 环境，也尝试从后端获取（可能更完整）
  if ((window as any).external?.sendMessage) {
    sendMessage('get_mock_data')
  }
}

// 提供操作给子组件
provide('actions', { connect, refresh, loadMock })

// 消息处理
const handleMessage = (event: any) => {
  const data = event.data || event
  if (!data || typeof data !== 'string') return
  
  try {
    const msg = JSON.parse(data)
    console.log('[App] Received:', msg.type)
    
    // 首先检查是否是 RPC 响应
    if (msg.type === 'rpc_response') {
      // RPC 响应由 rpc/index.ts 中的 handleRpcResponse 处理
      import('@/rpc').then(({ handleRpcResponse }) => {
        handleRpcResponse(msg)
      })
      return
    }
    
    // 原有的消息类型处理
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

// 初始化
onMounted(() => {
  // 监听消息
  window.addEventListener('message', handleMessage)
  
  // Photino 原生回调
  if ((window as any).external?.receiveMessage) {
    (window as any).external.receiveMessage(handleMessage)
  }
  
  // 立即加载 Mock 数据
  console.log('[App] Auto loading mock data on startup')
  loadMock()
  
  // 然后尝试连接 LCU
  if ((window as any).external?.sendMessage) {
    setTimeout(() => {
      console.log('[App] Attempting LCU connection...')
      sendMessage('connect')
    }, 1000)
  }
})
</script>

<template>
  <MainLayout />
</template>

<style>
/* 全局样式在 style.css 中定义 */
</style>
