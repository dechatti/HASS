import { useQuery } from '@tanstack/react-query'
import { getSystemInfo } from '@/lib/api'

export function DashboardPage() {
  const { data, isPending, isError, error } = useQuery({
    queryKey: ['system-info'],
    queryFn: getSystemInfo,
  })

  return (
    <section>
      <h1 className="mb-4 text-2xl font-semibold">Dashboard</h1>
      <div className="max-w-md rounded-lg border p-4">
        <h2 className="mb-2 font-medium">API status</h2>
        {isPending && <p className="text-muted-foreground">Connecting...</p>}
        {isError && (
          <p className="text-destructive">Cannot reach API: {error.message}</p>
        )}
        {data && (
          <dl className="grid grid-cols-[8rem_1fr] gap-y-1 text-sm">
            <dt className="text-muted-foreground">Name</dt>
            <dd>{data.name}</dd>
            <dt className="text-muted-foreground">Version</dt>
            <dd className="break-all">{data.version}</dd>
            <dt className="text-muted-foreground">Environment</dt>
            <dd>{data.environment}</dd>
            <dt className="text-muted-foreground">Server time (UTC)</dt>
            <dd>{data.serverTimeUtc}</dd>
          </dl>
        )}
      </div>
    </section>
  )
}