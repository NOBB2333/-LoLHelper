/**
 * RPC 风格的后端调用客户端
 * 类似 Go Wails 的前端调用后端方法
 * 
 * 使用方式:
 *   import { backend } from '@/rpc'
 *   const gameInfo = await backend.getGameInfo()
 *   const connected = await backend.connect()
 */

type RpcCallback = (result: any, error?: string) => void

// 等待中的 RPC 调用
const pendingCalls = new Map<string, RpcCallback>()

// 生成唯一 ID
let callId = 0
const generateId = () => `rpc_${++callId}_${Date.now()}`

// 发送 RPC 请求
function sendRpcRequest(method: string, params?: any): Promise<any> {
    return new Promise((resolve, reject) => {
        const id = generateId()

        // 注册回调
        pendingCalls.set(id, (result, error) => {
            pendingCalls.delete(id)
            if (error) {
                reject(new Error(error))
            } else {
                resolve(result)
            }
        })

        // 发送请求
        const message = JSON.stringify({
            type: 'rpc_request',
            id,
            method,
            params
        })

        if ((window as any).external?.sendMessage) {
            (window as any).external.sendMessage(message)
        } else {
            // 开发模式：模拟响应
            setTimeout(() => {
                pendingCalls.get(id)?.(null, 'Not connected to backend')
            }, 100)
        }

        // 超时处理 (10秒)
        setTimeout(() => {
            if (pendingCalls.has(id)) {
                pendingCalls.delete(id)
                reject(new Error(`RPC call '${method}' timed out`))
            }
        }, 10000)
    })
}

// 处理后端响应
export function handleRpcResponse(message: any) {
    if (message.type === 'rpc_response' && message.id) {
        const callback = pendingCalls.get(message.id)
        if (callback) {
            callback(message.result, message.error)
        }
    }
}

// 设置类型
export interface AppSettings {
    autoAcceptMatch: boolean
    autoAcceptDelay: number
    autoPickChampionId: number
    autoBanChampionId: number
    lolClientPath: string
}

// 英雄信息
export interface ChampionInfo {
    id: number
    name: string
    alias: string
}

// 后端方法代理
export const backend = {
    // =========== 连接相关 ===========

    /** 连接到 LCU 客户端 */
    connect: (): Promise<boolean> => sendRpcRequest('connect'),

    /** 获取当前游戏阶段 */
    getGamePhase: (): Promise<string> => sendRpcRequest('getGamePhase'),

    /** 获取完整的游戏信息（10名玩家数据） */
    getGameInfo: (): Promise<any> => sendRpcRequest('getGameInfo'),

    /** 获取 Mock 测试数据 */
    getMockData: (): Promise<any> => sendRpcRequest('getMockData'),

    /** 获取连接状态 */
    getStatus: (): Promise<{ connected: boolean }> => sendRpcRequest('getStatus'),

    // =========== 自动对局相关 ===========

    /** 接受对局 */
    acceptMatch: (): Promise<boolean> => sendRpcRequest('acceptMatch'),

    /** 获取对局准备状态 */
    getReadyCheckStatus: (): Promise<any> => sendRpcRequest('getReadyCheckStatus'),

    /** 获取选人阶段会话 */
    getChampSelectSession: (): Promise<any> => sendRpcRequest('getChampSelectSession'),

    /** 选择英雄 */
    selectChampion: (actionId: number, championId: number, complete = false): Promise<boolean> =>
        sendRpcRequest('selectChampion', { actionId, championId, complete }),

    /** 禁用英雄 */
    banChampion: (actionId: number, championId: number, complete = false): Promise<boolean> =>
        sendRpcRequest('banChampion', { actionId, championId, complete }),

    /** 获取英雄列表 */
    getChampions: (): Promise<ChampionInfo[]> => sendRpcRequest('getChampions'),

    // =========== 客户端启动 ===========

    /** 启动 LOL 客户端 */
    startLolClient: (): Promise<boolean> => sendRpcRequest('startLolClient'),

    /** 查找 LOL 客户端路径 */
    findLolClientPath: (): Promise<string | null> => sendRpcRequest('findLolClientPath'),

    // =========== 设置 ===========

    /** 获取设置 */
    getSettings: (): Promise<AppSettings> => sendRpcRequest('getSettings'),

    /** 保存设置 */
    saveSettings: (settings: AppSettings): Promise<boolean> => sendRpcRequest('saveSettings', settings),

    /** 通用方法调用（用于扩展） */
    call: <T = any>(method: string, params?: any): Promise<T> => sendRpcRequest(method, params)
}

export default backend
