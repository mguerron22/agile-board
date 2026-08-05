// Claves de almacenamiento centralizadas. El acceso se hace solo vía
// TokenStorageService (ningún componente toca el storage directamente).
export const StorageKeys = {
    accessToken: 'agileboard.accessToken'
} as const;
