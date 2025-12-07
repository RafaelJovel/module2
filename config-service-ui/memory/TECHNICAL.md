# TECHNICAL.md

## Technology Stack

### Core Technologies
- **React** 18+ - Component-based UI framework
- **TypeScript** 5+ - Type-safe JavaScript with strict mode enabled
- **Vite** - Fast build tool and development server

### Dependencies

#### Production Dependencies
- **React & React DOM** - Core framework libraries
- **Axios** - HTTP client for API communication
  - Configurable base URL
  - Request/response interceptors
  - Timeout handling
  - Type-safe responses

- **Monaco Editor** (@monaco-editor/react) - JSON configuration editor
  - Syntax highlighting
  - Built-in JSON validation
  - IntelliSense support
  - Configurable theme

- **React Router** - Client-side routing for SPA navigation

#### Development Dependencies
- **TypeScript Compiler** - Type checking and compilation
- **ESLint** - Code linting with Airbnb configuration
- **Prettier** - Code formatting
- **Vitest** - Fast unit test runner (Vite-native)
- **@testing-library/react** - React component testing utilities
- **@testing-library/user-event** - User interaction simulation
- **MSW (Mock Service Worker)** - API mocking for tests

## Development Setup

### Prerequisites
- **Node.js**: v18 or higher
- **npm**: v9 or higher (or yarn/pnpm equivalent)
- **Git**: For version control

### Installation
```bash
cd config-service-ui
npm install
```

### Development Server
```bash
npm run dev
# Runs on http://localhost:5173 (default Vite port)
```

### Build Process
```bash
# Development build
npm run build

# Production build (optimized)
npm run build -- --mode production

# Preview production build
npm run preview
```

### Testing
```bash
# Run all tests
npm test

# Run tests in watch mode
npm run test:watch

# Run tests with coverage
npm run test:coverage
```

### Code Quality
```bash
# Lint code
npm run lint

# Format code
npm run format

# Type check
npm run type-check
```

## Environment Configuration

### Environment Variables
- `VITE_API_BASE_URL` - Base URL for Configuration Service API
  - Development: `http://localhost:5000/api/v1`
  - Production: Set via deployment configuration

### Configuration Files
- **vite.config.ts** - Vite build configuration
- **tsconfig.json** - TypeScript compiler options
- **.eslintrc.json** - ESLint rules and configuration
- **.prettierrc** - Prettier formatting rules

## Technical Constraints

### Browser Support
- **Modern browsers only** (last 2 versions)
  - Chrome 90+
  - Firefox 88+
  - Safari 14+
  - Edge 90+
- ES2020+ features required
- No IE11 support

### TypeScript Configuration
- **Strict Mode Enabled**
  - `strict: true`
  - `noImplicitAny: true`
  - `strictNullChecks: true`
  - `strictFunctionTypes: true`
  - `noUnusedLocals: true`
  - `noUnusedParameters: true`

### Performance Targets
- **Initial Load**: < 3 seconds on 3G
- **Time to Interactive**: < 5 seconds
- **Lighthouse Score**: 90+ (Performance)
- **Bundle Size**: < 500KB (gzipped)

## API Integration

### Configuration Service Endpoints
Base URL: `/api/v1`

**Applications:**
- `GET /applications` - List all applications
- `GET /applications/{id}` - Get application by ID
- `POST /applications` - Create new application
- `PUT /applications/{id}` - Update application
- `DELETE /applications/{id}` - Delete application

**Configurations:**
- `GET /applications/{appId}/config` - Get application configuration
- `PUT /applications/{appId}/config` - Update application configuration

### API Client Configuration
- **Timeout**: 30 seconds
- **Retry Strategy**: 3 retries with exponential backoff
- **Error Handling**: Transform HTTP errors to user-friendly messages
- **Content-Type**: `application/json`

## Build Output

### Development Build
- Source maps enabled
- Hot Module Replacement (HMR) active
- Unminified code for debugging

### Production Build
```
dist/
├── index.html
├── assets/
│   ├── index.[hash].js    # Main application bundle
│   ├── index.[hash].css   # Compiled styles
│   └── vendor.[hash].js   # Third-party dependencies
└── favicon.ico
```

### Bundle Optimization
- **Code Splitting**: Automatic route-based splitting
- **Tree Shaking**: Remove unused code
- **Minification**: Terser for JS, cssnano for CSS
- **Compression**: Gzip and Brotli support

## Development Workflow Tools

### Git Hooks (via Husky)
- **pre-commit**: Run lint and format check
- **pre-push**: Run type check and tests

### VS Code Extensions (Recommended)
- ESLint
- Prettier - Code formatter
- TypeScript and JavaScript Language Features
- Vite

### Hot Module Replacement (HMR)
- React Fast Refresh enabled
- Preserves component state during development
- Instant feedback on code changes

## Deployment

### Static Hosting
Application can be deployed to any static hosting service:
- Netlify
- Vercel
- AWS S3 + CloudFront
- Azure Static Web Apps
- GitHub Pages

### Deployment Configuration
1. Build the production bundle: `npm run build`
2. Configure API base URL via environment variable
3. Upload `dist/` directory to hosting service
4. Configure routing to serve `index.html` for all routes (SPA support)

### CORS Requirements
Backend Configuration Service must allow CORS requests from the UI origin.

## Troubleshooting

### Common Issues

**Port Already in Use:**
```bash
# Change port in vite.config.ts or use
npm run dev -- --port 3000
```

**Type Errors:**
```bash
# Clear TypeScript cache
rm -rf node_modules/.cache
npm run type-check
```

**Build Failures:**
```bash
# Clear build cache
rm -rf dist node_modules/.vite
npm install
npm run build
```

**API Connection Issues:**
- Verify Configuration Service is running
- Check VITE_API_BASE_URL environment variable
- Verify CORS configuration on backend
