import { createRouter, createWebHashHistory } from 'vue-router'

const router = createRouter({
    history: createWebHashHistory(),
    routes: [
        {
            path: '/',
            redirect: '/game'
        },
        {
            path: '/game',
            name: 'game',
            component: () => import('@/pages/GamePage.vue'),
            meta: { title: '对局信息', icon: '🎮' }
        },
        {
            path: '/stats',
            name: 'stats',
            component: () => import('@/pages/StatsPage.vue'),
            meta: { title: '战绩统计', icon: '📊' }
        },
        {
            path: '/settings',
            name: 'settings',
            component: () => import('@/pages/SettingsPage.vue'),
            meta: { title: '设置', icon: '⚙️' }
        }
    ]
})

export default router
