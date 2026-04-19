const API_BASE_URL = 'http://localhost:5000/api/v1';

const api = {
    async request(method, endpoint, data = null) {
        // No client auth for public UI; requests are unauthenticated by default
        const headers = { 'Content-Type': 'application/json' };

        const config = {
            method,
            headers
        };

        if (data) {
            config.body = JSON.stringify(data);
        }

        try {
            const response = await fetch(`${API_BASE_URL}${endpoint}`, config);

            if (response.status === 401) {
                // Unauthorized: return null for callers to handle; no redirects in public UI
                return null;
            }

            const isJson = response.headers.get('content-type')?.includes('application/json');
            const result = isJson ? await response.json() : await response.text();

            if (!response.ok) {
                const detail = (result && typeof result === 'object') ? JSON.stringify(result) : result;
                const message = (result && result.message) ? result.message : detail || 'Request failed';
                console.error(`API Error Response (${method} ${endpoint}):`, result);
                throw new Error(message);
            }

            return result;
        } catch (error) {
            console.error(`API Error [${method} ${endpoint}]:`, error);
            throw error;
        }
    },

    get(endpoint) { return this.request('GET', endpoint); },
    post(endpoint, data) { return this.request('POST', endpoint, data); },
    put(endpoint, data) { return this.request('PUT', endpoint, data); },
    delete(endpoint) { return this.request('DELETE', endpoint); }
};
